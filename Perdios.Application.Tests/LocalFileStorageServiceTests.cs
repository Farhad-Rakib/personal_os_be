using System.Text;
using Microsoft.Extensions.Options;
using Perdios.Application.Common.Configuration;
using Perdios.Infrastructure.Storage;

namespace Perdios.Application.Tests;

public class LocalFileStorageServiceTests : IDisposable
{
    private readonly string _root;
    private readonly LocalFileStorageService _service;

    public LocalFileStorageServiceTests()
    {
        _root = Path.Combine(Path.GetTempPath(), "perdios-storage-tests-" + Guid.NewGuid());
        _service = new LocalFileStorageService(Options.Create(new StorageOptions { LocalRootPath = _root }));
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }

    private static Stream ContentStream(string text) => new MemoryStream(Encoding.UTF8.GetBytes(text));

    [Fact]
    public async Task SaveAsync_then_OpenReadAsync_roundtrips_the_content()
    {
        var storagePath = await _service.SaveAsync(ContentStream("hello world"), "report.pdf");

        await using var readStream = await _service.OpenReadAsync(storagePath);
        using var reader = new StreamReader(readStream);
        var content = await reader.ReadToEndAsync();

        Assert.Equal("hello world", content);
    }

    [Fact]
    public async Task SaveAsync_returns_a_path_under_the_documents_subfolder()
    {
        var storagePath = await _service.SaveAsync(ContentStream("x"), "report.pdf");

        Assert.StartsWith("documents/", storagePath);
        Assert.EndsWith("-report.pdf", storagePath);
    }

    [Fact]
    public async Task SaveAsync_strips_directory_components_from_a_malicious_fileName()
    {
        var storagePath = await _service.SaveAsync(ContentStream("x"), "../../../etc/passwd");

        Assert.DoesNotContain("..", storagePath);
        Assert.EndsWith("-passwd", storagePath);
    }

    [Theory]
    [InlineData("../../../etc/passwd")]
    [InlineData("documents/../../outside.txt")]
    public async Task OpenReadAsync_rejects_a_storagePath_that_escapes_the_root(string maliciousPath)
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.OpenReadAsync(maliciousPath));
    }

    [Fact]
    public void Delete_rejects_a_storagePath_that_escapes_the_root()
    {
        Assert.Throws<InvalidOperationException>(() => _service.Delete("../../outside.txt"));
    }

    [Fact]
    public async Task OpenReadAsync_throws_FileNotFoundException_for_a_valid_but_nonexistent_path()
    {
        await Assert.ThrowsAsync<FileNotFoundException>(() => _service.OpenReadAsync("documents/does-not-exist.pdf"));
    }

    [Fact]
    public async Task Delete_removes_the_saved_file_from_disk()
    {
        var storagePath = await _service.SaveAsync(ContentStream("x"), "report.pdf");

        _service.Delete(storagePath);

        await Assert.ThrowsAsync<FileNotFoundException>(() => _service.OpenReadAsync(storagePath));
    }
}
