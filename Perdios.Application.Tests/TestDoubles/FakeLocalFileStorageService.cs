using Perdios.Application.Common.Interfaces;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeLocalFileStorageService : ILocalFileStorageService
{
    private readonly Dictionary<string, byte[]> _files = new();
    public List<string> Deleted { get; } = new();
    public int SaveCallCount { get; private set; }

    public Task<string> SaveAsync(Stream content, string fileName, string subFolder = "documents", CancellationToken cancellationToken = default)
    {
        SaveCallCount++;
        using var memoryStream = new MemoryStream();
        content.CopyTo(memoryStream);
        var storagePath = $"{subFolder}/{Guid.NewGuid()}-{fileName}";
        _files[storagePath] = memoryStream.ToArray();
        return Task.FromResult(storagePath);
    }

    public Task<Stream> OpenReadAsync(string storagePath, CancellationToken cancellationToken = default)
    {
        if (!_files.TryGetValue(storagePath, out var bytes))
            throw new FileNotFoundException("The requested file does not exist.", storagePath);

        return Task.FromResult<Stream>(new MemoryStream(bytes));
    }

    public void Delete(string storagePath)
    {
        _files.Remove(storagePath);
        Deleted.Add(storagePath);
    }
}
