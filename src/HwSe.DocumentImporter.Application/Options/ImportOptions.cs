using System.Collections.Generic;

namespace HwSe.DocumentImporter.Application.Options;

public class ImportOptions
{
    public const string SectionName = "ImportOptions";

    public string UsuarioId { get; set; } = "IMPORTADOR_BATCH";
    public int DocumentoEstatusId { get; set; } = 1;
    public int ExpedienteDoctoEstatusId { get; set; } = 1;
    public int ExpedienteEmpleadoEstatusId { get; set; } = 1;
    public int DefaultIIdSistemaNomina { get; set; } = 0;
    public string DefaultNumemp { get; set; } = "0";
    public bool CreateHistoryRecords { get; set; } = true;
    public bool DryRun { get; set; } = false;
    public bool Recursive { get; set; } = true;
    public bool IgnoreCase { get; set; } = true;
    public bool ContinueOnError { get; set; } = true;
    public List<string> AllowedExtensions { get; set; } = [".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx"];

    public bool GenerateUnmappedFilesReport { get; set; } = true;
    public string ExcelReportPath { get; set; } = "reports/UnmappedFiles.xlsx";

    // Defaults for new employees
    public string? DefaultRfc { get; set; }
    public int? DefaultCajonId { get; set; }
    public bool? DefaultCompleto { get; set; }
    public string? DefaultObservaciones { get; set; }
}
