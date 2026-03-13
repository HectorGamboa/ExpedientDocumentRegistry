using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ClosedXML.Excel;
using HwSe.DocumentImporter.Application.Interfaces;
using HwSe.DocumentImporter.Application.Models;
using HwSe.DocumentImporter.Application.Options;
using HwSe.DocumentImporter.Domain.Entities;
using HwSe.DocumentImporter.Infrastructure.Persistence;

namespace HwSe.DocumentImporter.Infrastructure.Services;

public class ImporterService : IImporterService
{
    private readonly DocumentImporterDbContext _context;
    private readonly IRemoteFileProvider _fileProvider;
    private readonly ImportOptions _options;
    private readonly ILogger<ImporterService> _logger;
    private readonly List<UnmappedFileReportItem> _unmappedFiles = new();

    public ImporterService(
        DocumentImporterDbContext context,
        IRemoteFileProvider fileProvider,
        IOptions<ImportOptions> options,
        ILogger<ImporterService> logger)
    {
        _context = context;
        _fileProvider = fileProvider;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<ImportSummary> RunImportAsync(string? curpFilter = null, int? maxEmployees = null, CancellationToken ct = default)
    {
        var summary = new ImportSummary();
        _unmappedFiles.Clear();
        _logger.LogInformation("Starting import process. DryRun: {DryRun}", _options.DryRun);

        try
        {
            var subcarpetasMap = await _context.ExpedienteSubcarpetas
                .ToDictionaryAsync(s => s.Nombre.Trim().ToUpper(), s => s.ExpedienteSubcarpetaId, ct);

            var employeeFolders = await _fileProvider.EnumerateEmployeeFoldersAsync();

            if (!string.IsNullOrWhiteSpace(curpFilter))
            {
                employeeFolders = employeeFolders.Where(f => f.Name.Equals(curpFilter, StringComparison.OrdinalIgnoreCase));
            }

            int count = 0;
            foreach (var folder in employeeFolders)
            {
                if (ct.IsCancellationRequested) break;
                if (maxEmployees.HasValue && count >= maxEmployees.Value) break;

                summary.TotalEmployeesScanned++;
                _logger.LogInformation("Processing employee folder: {FolderName}", folder.Name);

                try
                {
                    await ProcessEmployeeAsync(folder, subcarpetasMap, summary, ct);
                }
                catch (Exception ex)
                {
                    summary.TotalErrors++;
                    _logger.LogError(ex, "Error processing employee {Curp}", folder.Name);
                    if (!_options.ContinueOnError) throw;
                }

                count++;
            }
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Fatal error during import process");
            summary.TotalErrors++;
            if (!_options.ContinueOnError) throw;
        }

        if (_options.GenerateUnmappedFilesReport)
        {
            GenerateExcelReport();
        }

        _logger.LogInformation("Import process finished. Summary:\n{Summary}", summary.ToString());
        return summary;
    }

    private async Task ProcessEmployeeAsync(RemoteFolder folder, Dictionary<string, int> subcarpetasMap, ImportSummary summary, CancellationToken ct)
    {
        string curp = folder.Name.Trim().ToUpper();

        var employee = await _context.ExpedienteEmpleados
            .Include(e => e.ExpedienteDoctos)
            .FirstOrDefaultAsync(e => e.Curp == curp, ct);

        if (employee == null)
        {
            employee = new ExpedienteEmpleado
            {
                Curp = curp,
                Numemp = _options.DefaultNumemp,
                IIdSistemaNomina = _options.DefaultIIdSistemaNomina,
                EstatusId = _options.ExpedienteEmpleadoEstatusId,
                FechaRegistro = DateTime.UtcNow,
                UsuarioId = _options.UsuarioId,
                Rfc = _options.DefaultRfc,
                CajonId = _options.DefaultCajonId,
                Completo = _options.DefaultCompleto,
                Observaciones = _options.DefaultObservaciones
            };

            if (!_options.DryRun)
            {
                _context.ExpedienteEmpleados.Add(employee);
                await _context.SaveChangesAsync(ct);

                if (_options.CreateHistoryRecords)
                {
                    _context.ExpedienteEmpleadoHistoriales.Add(new ExpedienteEmpleadoHistorial
                    {
                        ExpedienteEmpleadoId = employee.ExpedienteEmpleadoId,
                        EstatusId = employee.EstatusId,
                        FechaRegistro = employee.FechaRegistro,
                        UsuarioId = employee.UsuarioId,
                        Observaciones = "Created during import"
                    });
                    await _context.SaveChangesAsync(ct);
                }
                summary.TotalEmployeesCreated++;
            }
            _logger.LogInformation("Created new employee record for CURP: {Curp}", curp);
        }

        await foreach (var file in _fileProvider.EnumerateFilesRecursivelyAsync(folder).WithCancellation(ct))
        {
            summary.TotalFilesScanned++;

            if (!_options.AllowedExtensions.Any(ext => file.Extension.Equals(ext, StringComparison.OrdinalIgnoreCase)))
            {
                _logger.LogDebug("Skipping file {FileName} due to extension filter", file.Name);
                continue;
            }

            try
            {
                await ProcessFileAsync(employee, file, subcarpetasMap, summary, ct);
            }
            catch (Exception ex)
            {
                summary.TotalErrors++;
                _logger.LogError(ex, "Error processing file {FileName} for employee {Curp}", file.Name, curp);
                if (!_options.ContinueOnError) throw;
            }
        }
    }

    private async Task ProcessFileAsync(ExpedienteEmpleado employee, RemoteFile file, Dictionary<string, int> subcarpetasMap, ImportSummary summary, CancellationToken ct)
    {
        string originalName = file.Name;
        string normalizedOriginalName = originalName.Trim();
        if (_options.IgnoreCase) normalizedOriginalName = normalizedOriginalName.ToUpper();

        // Rule: same OriginalFileName + same employee = duplicate
        var existingDoc = await _context.Documentos
            .FirstOrDefaultAsync(d => d.Curp == employee.Curp && d.NombreArchivoOriginal == originalName, ct);

        Documento documento;
        if (existingDoc == null)
        {
            documento = new Documento
            {
                DocumentoId = 0,
                NombreArchivoOriginal = originalName,
                NombreArchivo = Guid.NewGuid().ToString(),
                Extension = file.Extension,
                Url = file.RelativePath,
                Curp = employee.Curp,
                Numemp = employee.Numemp,
                Rfc = employee.Rfc,
                FechaDocumento = file.LastWriteTime,
                EstatusId = _options.DocumentoEstatusId,
                FechaRegistro = DateTime.UtcNow,
                UsuarioId = _options.UsuarioId,
                TipoDoctoId = null // Points to future mapping logic
            };

            if (!_options.DryRun)
            {
                _context.Documentos.Add(documento);
                await _context.SaveChangesAsync(ct);
                summary.TotalDocumentsCreated++;
            }
            _logger.LogInformation("Created new Documento: {OriginalName} for CURP: {Curp}", originalName, employee.Curp);
        }
        else
        {
            documento = existingDoc;
            _logger.LogDebug("Documento already exists: {OriginalName} for CURP: {Curp}", originalName, employee.Curp);
        }

        // Check relationship
        var existingRelation = await _context.ExpedienteDoctos
            .FirstOrDefaultAsync(ed => ed.ExpedienteEmpleadoId == employee.ExpedienteEmpleadoId && ed.DocumentoId == documento.DocumentoId, ct);

        if (existingRelation == null)
        {
            int? subcarpetaId = null;
            string parentFolder = file.ParentFolderName.Trim().ToUpper();
            if (subcarpetasMap.TryGetValue(parentFolder, out int id))
            {
                subcarpetaId = id;
            }

            var relation = new ExpedienteDocto
            {
                ExpedienteEmpleadoId = employee.ExpedienteEmpleadoId,
                DocumentoId = documento.DocumentoId,
                EstatusId = _options.ExpedienteDoctoEstatusId,
                FechaRegistro = DateTime.UtcNow,
                UsuarioId = _options.UsuarioId,
                ExpedienteSubcarpetaId = subcarpetaId,
                Observaciones = file.RelativePath
            };

            if (subcarpetaId == null)
            {
                _unmappedFiles.Add(new UnmappedFileReportItem
                {
                    Curp = employee.Curp,
                    FolderName = file.ParentFolderName,
                    RelativePath = file.RelativePath,
                    FileName = file.Name
                });
            }

            if (!_options.DryRun)
            {
                _context.ExpedienteDoctos.Add(relation);
                if (_options.CreateHistoryRecords)
                {
                    _context.ExpedienteDoctoHistoriales.Add(new ExpedienteDoctoHistorial
                    {
                        ExpedienteEmpleadoId = relation.ExpedienteEmpleadoId,
                        DocumentoId = relation.DocumentoId,
                        EstatusId = relation.EstatusId,
                        FechaRegistro = relation.FechaRegistro,
                        UsuarioId = relation.UsuarioId,
                        Observaciones = "Created during import"
                    });
                }
                await _context.SaveChangesAsync(ct);
                summary.TotalExpedienteDoctoCreated++;
            }
            _logger.LogInformation("Created relationship for Documento {DocId} and Employee {EmpId}", documento.DocumentoId, employee.ExpedienteEmpleadoId);
        }
        else
        {
            summary.TotalSkippedDuplicates++;
            _logger.LogDebug("Relationship already exists for Documento {DocId} and Employee {EmpId}", documento.DocumentoId, employee.ExpedienteEmpleadoId);
        }
    }

    private void GenerateExcelReport()
    {
        if (!_unmappedFiles.Any())
        {
            _logger.LogInformation("No unmapped files found, skipping Excel report generation.");
            return;
        }

        try
        {
            _logger.LogInformation("Generating Excel report for {Count} unmapped files.", _unmappedFiles.Count);

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Unmapped Files");

            // Headers
            worksheet.Cell(1, 1).Value = "CURP (Carpeta Ubicación)";
            worksheet.Cell(1, 2).Value = "Carpeta en la que se encuentra";
            worksheet.Cell(1, 3).Value = "Ruta relativa";
            worksheet.Cell(1, 4).Value = "Nombre archivo";

            // Formatting headers
            var headerRange = worksheet.Range(1, 1, 1, 4);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

            // Data
            for (int i = 0; i < _unmappedFiles.Count; i++)
            {
                var item = _unmappedFiles[i];
                worksheet.Cell(i + 2, 1).Value = item.Curp;
                worksheet.Cell(i + 2, 2).Value = item.FolderName;
                worksheet.Cell(i + 2, 3).Value = item.RelativePath;
                worksheet.Cell(i + 2, 4).Value = item.FileName;
            }

            worksheet.Columns().AdjustToContents();

            string fullPath = Path.GetFullPath(_options.ExcelReportPath);
            string? directory = Path.GetDirectoryName(fullPath);
            if (directory != null && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            workbook.SaveAs(fullPath);
            _logger.LogInformation("Excel report saved to: {Path}", fullPath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate Excel report.");
        }
    }
}
