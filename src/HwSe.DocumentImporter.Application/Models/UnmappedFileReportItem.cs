namespace HwSe.DocumentImporter.Application.Models;

public class UnmappedFileReportItem
{
    public string Curp { get; set; } = null!;
    public string FolderName { get; set; } = null!;
    public string RelativePath { get; set; } = null!;
    public string FileName { get; set; } = null!;
}
