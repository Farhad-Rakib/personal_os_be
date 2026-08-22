using Microsoft.Extensions.Options;
using Perdios.Application.Common.Configuration;
using Perdios.Application.Common.Interfaces;

namespace Perdios.Infrastructure.Storage;

public sealed class LocalFileStorageService : ILocalFileStorageService
{
    private readonly string _root;

    public LocalFileStorageService(IOptions<StorageOptions> options)
    {
        _root = Path.GetFullPath(options.Value.LocalRootPath);
    }

    public async Task<string> SaveAsync(Stream content, string fileName, string subFolder = "documents", CancellationToken cancellationToken = default)
    {
        var relativePath = Path.Combine(subFolder, $"{Guid.NewGuid()}-{SanitizeFileName(fileName)}");
        var fullPath = ResolveFullPath(relativePath);

        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using (var fileStream = File.Create(fullPath))
        {
            await content.CopyToAsync(fileStream, cancellationToken);
        }

        return ToStoragePath(relativePath);
    }

    public Task<Stream> OpenReadAsync(string storagePath, CancellationToken cancellationToken = default)
    {
        var fullPath = ResolveFullPath(storagePath);
        if (!File.Exists(fullPath))
            throw new FileNotFoundException("The requested file does not exist.", storagePath);

        Stream stream = File.OpenRead(fullPath);
        return Task.FromResult(stream);
    }

    public void Delete(string storagePath)
    {
        var fullPath = ResolveFullPath(storagePath);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }

    private string ResolveFullPath(string storagePath)
    {
        var combined = Path.GetFullPath(Path.Combine(_root, storagePath));
        if (!combined.StartsWith(_root + Path.DirectorySeparatorChar, StringComparison.Ordinal) && combined != _root)
            throw new InvalidOperationException("Resolved storage path escapes the configured storage root.");

        return combined;
    }

    private static string ToStoragePath(string relativePath) => relativePath.Replace(Path.DirectorySeparatorChar, '/');

    private static string SanitizeFileName(string fileName)
    {
        var name = Path.GetFileName(fileName);
        var invalidChars = Path.GetInvalidFileNameChars();
        var sanitized = new string(name.Select(c => invalidChars.Contains(c) ? '_' : c).ToArray());
        return string.IsNullOrWhiteSpace(sanitized) ? "file" : sanitized;
    }
}
