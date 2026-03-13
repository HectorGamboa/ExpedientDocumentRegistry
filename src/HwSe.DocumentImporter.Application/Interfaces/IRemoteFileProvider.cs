using System.Collections.Generic;
using System.Threading.Tasks;
using HwSe.DocumentImporter.Application.Models;

namespace HwSe.DocumentImporter.Application.Interfaces;

public interface IRemoteFileProvider
{
    Task<IEnumerable<RemoteFolder>> EnumerateEmployeeFoldersAsync();
    IAsyncEnumerable<RemoteFile> EnumerateFilesRecursivelyAsync(RemoteFolder employeeFolder);
}
