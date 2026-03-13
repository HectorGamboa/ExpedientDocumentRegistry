using System;

namespace HwSe.DocumentImporter.Application.Models;

public class RemoteFile
{
    public string Name { get; set; } = null!;
    public string FullPath { get; set; } = null!;
    public string RelativePath { get; set; } = null!;
    public string Extension { get; set; } = null!;
    public DateTime LastWriteTime { get; set; }
    public string ParentFolderName { get; set; } = null!;
}

public class RemoteFolder
{
    public string Name { get; set; } = null!;
    public string FullPath { get; set; } = null!;
}
