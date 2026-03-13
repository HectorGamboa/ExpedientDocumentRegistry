namespace HwSe.DocumentImporter.Application.Models;

public class ImportSummary
{
    public int TotalEmployeesScanned { get; set; }
    public int TotalEmployeesCreated { get; set; }
    public int TotalFilesScanned { get; set; }
    public int TotalDocumentsCreated { get; set; }
    public int TotalExpedienteDoctoCreated { get; set; }
    public int TotalSkippedDuplicates { get; set; }
    public int TotalErrors { get; set; }

    public override string ToString()
    {
        return $"""
            Import Summary:
            ---------------------------
            Employees Scanned:      {TotalEmployeesScanned}
            Employees Created:      {TotalEmployeesCreated}
            Files Scanned:          {TotalFilesScanned}
            Documents Created:      {TotalDocumentsCreated}
            Relationships Created:  {TotalExpedienteDoctoCreated}
            Duplicates Skipped:     {TotalSkippedDuplicates}
            Errors Encountered:     {TotalErrors}
            ---------------------------
            """;
    }
}
