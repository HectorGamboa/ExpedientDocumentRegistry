using System.Threading;
using System.Threading.Tasks;
using HwSe.DocumentImporter.Application.Models;

namespace HwSe.DocumentImporter.Application.Interfaces;

public interface IImporterService
{
    Task<ImportSummary> RunImportAsync(string? curpFilter = null, int? maxEmployees = null, CancellationToken ct = default);
}
