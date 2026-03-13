namespace HwSe.DocumentImporter.Application.Options;

public class RemoteFileSourceOptions
{
    public const string SectionName = "RemoteFileSource";

    public string Provider { get; set; } = "UNC";
    public string Host { get; set; } = string.Empty;
    public string RootPath { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Domain { get; set; } = string.Empty;
}
