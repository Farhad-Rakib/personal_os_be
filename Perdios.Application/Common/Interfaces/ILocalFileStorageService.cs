namespace Perdios.Application.Common.Interfaces;

/// <summary>
/// Local-disk file storage under a configured root
/// (<c>Storage:LocalRootPath</c>). <see cref="SaveAsync"/> generates the
/// storage path itself (<c>{subFolder}/{guid}-{sanitized-filename}</c>) —
/// callers never construct or pass back a path of their own, so a
/// client-supplied value can never reach the filesystem layer.
/// </summary>
public interface ILocalFileStorageService
{
    Task<string> SaveAsync(Stream content, string fileName, string subFolder = "documents", CancellationToken cancellationToken = default);

    Task<Stream> OpenReadAsync(string storagePath, CancellationToken cancellationToken = default);

    void Delete(string storagePath);
}
