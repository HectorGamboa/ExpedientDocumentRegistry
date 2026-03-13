using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using HwSe.DocumentImporter.Application.Interfaces;
using HwSe.DocumentImporter.Application.Models;
using HwSe.DocumentImporter.Application.Options;

namespace HwSe.DocumentImporter.Infrastructure.Providers;

public class LocalRemoteFileProvider : IRemoteFileProvider
{
    private readonly RemoteFileSourceOptions _options;

    public LocalRemoteFileProvider(IOptions<RemoteFileSourceOptions> options)
    {
        _options = options.Value;
    }

    public Task<IEnumerable<RemoteFolder>> EnumerateEmployeeFoldersAsync()
    {
        // In a real scenario with UNC and credentials, we might use Win32 API or Impersonation here.
        // For this implementation, we assume the process has access or the path is locally accessible.

        if (!Directory.Exists(_options.RootPath))
        {
            throw new DirectoryNotFoundException($"The root path {_options.RootPath} does not exist. Ensure the server is accessible.");
        }

        var directories = Directory.EnumerateDirectories(_options.RootPath)
            .Select(d => new RemoteFolder
            {
                Name = Path.GetFileName(d),
                FullPath = d
            });

        return Task.FromResult(directories);
    }

    public async IAsyncEnumerable<RemoteFile> EnumerateFilesRecursivelyAsync(RemoteFolder employeeFolder)
    {
        var rootUri = new Uri(_options.RootPath.EndsWith(Path.DirectorySeparatorChar) ? _options.RootPath : _options.RootPath + Path.DirectorySeparatorChar);

        var files = Directory.EnumerateFiles(employeeFolder.FullPath, "*.*", SearchOption.AllDirectories);

        foreach (var file in files)
        {
            var fileInfo = new FileInfo(file);
            var fileUri = new Uri(file);

            // Get relative path from root
            string relativePath = rootUri.MakeRelativeUri(fileUri).ToString();
            relativePath = Uri.UnescapeDataString(relativePath).Replace('/', Path.DirectorySeparatorChar);

            yield return new RemoteFile
            {
                Name = fileInfo.Name,
                FullPath = file,
                RelativePath = relativePath,
                Extension = fileInfo.Extension,
                LastWriteTime = fileInfo.LastWriteTimeUtc,
                ParentFolderName = Path.GetFileName(Path.GetDirectoryName(file)!)
            };
        }

        await Task.CompletedTask;
    }
}
