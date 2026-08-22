using System.Text;
using Microsoft.Extensions.Options;
using Perdios.Application.Common.Configuration;
using Perdios.Application.Common.Exceptions;
using Perdios.Application.PropertyDocuments;
using Perdios.Application.PropertyDocuments.Dtos;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Enums;

namespace Perdios.Application.Tests;

public class PropertyDocumentServiceTests
{
    private const long UserId = 1;
    private const long OtherUserId = 2;

    private sealed record Harness(
        PropertyDocumentService Service,
        FakePropertyDocumentRepository Repository,
        FakeDocumentAttachmentRepository AttachmentRepository,
        FakeLocalFileStorageService FileStorageService,
        FakeUnitOfWork UnitOfWork);

    private static Harness CreateHarness(int maxFileSizeMb = 10)
    {
        var attachmentRepository = new FakeDocumentAttachmentRepository();
        var repository = new FakePropertyDocumentRepository(attachmentRepository);
        var fileStorageService = new FakeLocalFileStorageService();
        var unitOfWork = new FakeUnitOfWork();

        var service = new PropertyDocumentService(
            repository,
            attachmentRepository,
            fileStorageService,
            unitOfWork,
            Options.Create(new StorageOptions { MaxFileSizeMb = maxFileSizeMb }));

        return new Harness(service, repository, attachmentRepository, fileStorageService, unitOfWork);
    }

    private static CreatePropertyDocumentRequestDto ValidCreateRequest(DateTime? expiryDate = null) =>
        new("Passport", DocumentCategory.IdentityDocument, "Immigration Dept", DateTime.UtcNow.AddYears(-2), expiryDate, "Notes");

    private static Stream ContentStream(string text = "file contents") => new MemoryStream(Encoding.UTF8.GetBytes(text));

    [Fact]
    public async Task CreateAsync_creates_a_document()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        Assert.Equal("Passport", result.Title);
        Assert.Empty(result.Attachments);
    }

    [Fact]
    public async Task GetByIdAsync_throws_NotFound_for_another_users_document()
    {
        var h = CreateHarness();
        var document = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        await Assert.ThrowsAsync<PropertyDocumentNotFoundException>(() => h.Service.GetByIdAsync(OtherUserId, document.Id));
    }

    [Fact]
    public async Task GetAllAsync_filters_by_category()
    {
        var h = CreateHarness();
        await h.Service.CreateAsync(UserId, new CreatePropertyDocumentRequestDto("Passport", DocumentCategory.IdentityDocument, null, null, null, null));
        await h.Service.CreateAsync(UserId, new CreatePropertyDocumentRequestDto("Car Registration", DocumentCategory.Vehicle, null, null, null, null));

        var documents = await h.Service.GetAllAsync(UserId, DocumentCategory.Vehicle);

        var document = Assert.Single(documents);
        Assert.Equal("Car Registration", document.Title);
    }

    [Theory]
    [InlineData(30, true)]
    [InlineData(60, true)]
    [InlineData(90, false)]
    public async Task IsExpiringSoon_reflects_the_60_day_lookahead_window(int daysFromNow, bool expected)
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest(DateTime.UtcNow.AddDays(daysFromNow)));

        Assert.Equal(expected, result.IsExpiringSoon);
    }

    [Fact]
    public async Task IsExpiringSoon_is_true_for_an_already_expired_document()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest(DateTime.UtcNow.AddDays(-5)));

        Assert.True(result.IsExpiringSoon);
    }

    [Fact]
    public async Task IsExpiringSoon_is_false_when_there_is_no_expiry_date()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest(expiryDate: null));

        Assert.False(result.IsExpiringSoon);
    }

    [Fact]
    public async Task UploadAttachmentAsync_stores_the_file_and_returns_its_metadata()
    {
        var h = CreateHarness();
        var document = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        var attachment = await h.Service.UploadAttachmentAsync(UserId, document.Id, ContentStream(), "id-scan.pdf", "application/pdf", 1024);

        Assert.Equal("id-scan.pdf", attachment.FileName);
        Assert.Equal(1024, attachment.FileSizeBytes);
    }

    [Fact]
    public async Task UploadAttachmentAsync_rejects_a_disallowed_extension_before_writing_to_disk()
    {
        var h = CreateHarness();
        var document = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        await Assert.ThrowsAsync<InvalidAttachmentException>(
            () => h.Service.UploadAttachmentAsync(UserId, document.Id, ContentStream(), "malware.exe", "application/octet-stream", 1024));

        Assert.Equal(0, h.FileStorageService.SaveCallCount);
    }

    [Fact]
    public async Task UploadAttachmentAsync_rejects_a_file_over_the_configured_max_size()
    {
        var h = CreateHarness(maxFileSizeMb: 1);
        var document = await h.Service.CreateAsync(UserId, ValidCreateRequest());
        var overSizeBytes = 2L * 1024 * 1024;

        await Assert.ThrowsAsync<InvalidAttachmentException>(
            () => h.Service.UploadAttachmentAsync(UserId, document.Id, ContentStream(), "id-scan.pdf", "application/pdf", overSizeBytes));

        Assert.Equal(0, h.FileStorageService.SaveCallCount);
    }

    [Fact]
    public async Task DownloadAttachmentAsync_returns_the_saved_content()
    {
        var h = CreateHarness();
        var document = await h.Service.CreateAsync(UserId, ValidCreateRequest());
        var attachment = await h.Service.UploadAttachmentAsync(UserId, document.Id, ContentStream("secret scan"), "id-scan.pdf", "application/pdf", 11);

        var (content, fileName, contentType) = await h.Service.DownloadAttachmentAsync(UserId, document.Id, attachment.Id);

        using var reader = new StreamReader(content);
        Assert.Equal("secret scan", await reader.ReadToEndAsync());
        Assert.Equal("id-scan.pdf", fileName);
        Assert.Equal("application/pdf", contentType);
    }

    [Fact]
    public async Task DeleteAsync_deletes_every_attachment_file_from_disk()
    {
        var h = CreateHarness();
        var document = await h.Service.CreateAsync(UserId, ValidCreateRequest());
        await h.Service.UploadAttachmentAsync(UserId, document.Id, ContentStream(), "a.pdf", "application/pdf", 4);
        await h.Service.UploadAttachmentAsync(UserId, document.Id, ContentStream(), "b.png", "image/png", 4);

        await h.Service.DeleteAsync(UserId, document.Id);

        Assert.Equal(2, h.FileStorageService.Deleted.Count);
    }

    [Fact]
    public async Task DeleteAttachmentAsync_removes_the_file_and_the_record()
    {
        var h = CreateHarness();
        var document = await h.Service.CreateAsync(UserId, ValidCreateRequest());
        var attachment = await h.Service.UploadAttachmentAsync(UserId, document.Id, ContentStream(), "a.pdf", "application/pdf", 4);

        await h.Service.DeleteAttachmentAsync(UserId, document.Id, attachment.Id);

        Assert.Null(await h.AttachmentRepository.GetByIdForDocumentAsync(attachment.Id, document.Id));
        Assert.Single(h.FileStorageService.Deleted);
    }

    [Fact]
    public async Task DeleteAttachmentAsync_throws_NotFound_for_an_attachment_that_does_not_belong_to_the_document()
    {
        var h = CreateHarness();
        var documentA = await h.Service.CreateAsync(UserId, ValidCreateRequest());
        var documentB = await h.Service.CreateAsync(UserId, ValidCreateRequest());
        var attachment = await h.Service.UploadAttachmentAsync(UserId, documentA.Id, ContentStream(), "a.pdf", "application/pdf", 4);

        await Assert.ThrowsAsync<DocumentAttachmentNotFoundException>(
            () => h.Service.DeleteAttachmentAsync(UserId, documentB.Id, attachment.Id));
    }
}
