using Microsoft.Extensions.Options;
using Perdios.Application.Common;
using Perdios.Application.Common.Configuration;
using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.PropertyDocuments.Dtos;
using Perdios.Domain.Entities;

namespace Perdios.Application.PropertyDocuments;

public sealed class PropertyDocumentService : IPropertyDocumentService
{
    private readonly IPropertyDocumentRepository _propertyDocumentRepository;
    private readonly IDocumentAttachmentRepository _documentAttachmentRepository;
    private readonly ILocalFileStorageService _fileStorageService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly StorageOptions _storageOptions;

    public PropertyDocumentService(
        IPropertyDocumentRepository propertyDocumentRepository,
        IDocumentAttachmentRepository documentAttachmentRepository,
        ILocalFileStorageService fileStorageService,
        IUnitOfWork unitOfWork,
        IOptions<StorageOptions> storageOptions)
    {
        _propertyDocumentRepository = propertyDocumentRepository;
        _documentAttachmentRepository = documentAttachmentRepository;
        _fileStorageService = fileStorageService;
        _unitOfWork = unitOfWork;
        _storageOptions = storageOptions.Value;
    }

    public async Task<IReadOnlyList<PropertyDocumentDto>> GetAllAsync(long userId, string? category, CancellationToken cancellationToken = default)
    {
        var documents = await _propertyDocumentRepository.GetAllByUserIdAsync(userId, category, cancellationToken);
        return documents.Select(ToDto).ToList();
    }

    public async Task<PropertyDocumentDto> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var document = await GetOwnedAsync(userId, id, cancellationToken);
        return ToDto(document);
    }

    public async Task<PropertyDocumentDto> CreateAsync(long userId, CreatePropertyDocumentRequestDto request, CancellationToken cancellationToken = default)
    {
        var document = new PropertyDocument
        {
            UserId = userId,
            Title = request.Title,
            Category = request.Category,
            IssuingAuthority = request.IssuingAuthority,
            IssueDate = request.IssueDate,
            ExpiryDate = request.ExpiryDate,
            Notes = request.Notes
        };

        await _propertyDocumentRepository.AddAsync(document, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(document);
    }

    public async Task<PropertyDocumentDto> UpdateAsync(long userId, long id, UpdatePropertyDocumentRequestDto request, CancellationToken cancellationToken = default)
    {
        var document = await GetOwnedAsync(userId, id, cancellationToken);

        document.Title = request.Title;
        document.Category = request.Category;
        document.IssuingAuthority = request.IssuingAuthority;
        document.IssueDate = request.IssueDate;
        document.ExpiryDate = request.ExpiryDate;
        document.Notes = request.Notes;

        _propertyDocumentRepository.Update(document);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(document);
    }

    public async Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var document = await GetOwnedAsync(userId, id, cancellationToken);

        foreach (var attachment in document.Attachments)
        {
            _fileStorageService.Delete(attachment.StoragePath);
        }

        _propertyDocumentRepository.Delete(document);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<DocumentAttachmentDto> UploadAttachmentAsync(
        long userId, long documentId, Stream content, string fileName, string contentType, long fileSizeBytes, CancellationToken cancellationToken = default)
    {
        var document = await GetOwnedAsync(userId, documentId, cancellationToken);

        if (!AllowedAttachmentTypes.IsAllowed(fileName, contentType))
        {
            throw new InvalidAttachmentException(
                $"Unsupported file type. Allowed types: {string.Join(", ", AllowedAttachmentTypes.Extensions)}.");
        }

        var maxBytes = _storageOptions.MaxFileSizeMb * 1024L * 1024L;
        if (fileSizeBytes > maxBytes)
        {
            throw new InvalidAttachmentException($"File exceeds the maximum size of {_storageOptions.MaxFileSizeMb} MB.");
        }

        var storagePath = await _fileStorageService.SaveAsync(content, fileName, cancellationToken: cancellationToken);

        var attachment = new DocumentAttachment
        {
            PropertyDocumentId = document.Id,
            FileName = Path.GetFileName(fileName),
            ContentType = contentType,
            FileSizeBytes = fileSizeBytes,
            StoragePath = storagePath
        };

        await _documentAttachmentRepository.AddAsync(attachment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToAttachmentDto(attachment);
    }

    public async Task<(Stream Content, string FileName, string ContentType)> DownloadAttachmentAsync(
        long userId, long documentId, long attachmentId, CancellationToken cancellationToken = default)
    {
        await GetOwnedAsync(userId, documentId, cancellationToken);

        var attachment = await _documentAttachmentRepository.GetByIdForDocumentAsync(attachmentId, documentId, cancellationToken)
            ?? throw new DocumentAttachmentNotFoundException();

        var stream = await _fileStorageService.OpenReadAsync(attachment.StoragePath, cancellationToken);
        return (stream, attachment.FileName, attachment.ContentType);
    }

    public async Task DeleteAttachmentAsync(long userId, long documentId, long attachmentId, CancellationToken cancellationToken = default)
    {
        await GetOwnedAsync(userId, documentId, cancellationToken);

        var attachment = await _documentAttachmentRepository.GetByIdForDocumentAsync(attachmentId, documentId, cancellationToken)
            ?? throw new DocumentAttachmentNotFoundException();

        _fileStorageService.Delete(attachment.StoragePath);
        _documentAttachmentRepository.Delete(attachment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<PropertyDocument> GetOwnedAsync(long userId, long id, CancellationToken cancellationToken)
    {
        return await _propertyDocumentRepository.GetByIdForUserAsync(id, userId, cancellationToken)
            ?? throw new PropertyDocumentNotFoundException();
    }

    private static PropertyDocumentDto ToDto(PropertyDocument document) => new(
        document.Id,
        document.Title,
        document.Category,
        document.IssuingAuthority,
        document.IssueDate,
        document.ExpiryDate,
        document.Notes,
        IsExpiringSoon: document.ExpiryDate.HasValue && document.ExpiryDate.Value <= DateTime.UtcNow.AddDays(AttentionWindow.LookaheadDays),
        document.Attachments.Select(ToAttachmentDto).ToList());

    private static DocumentAttachmentDto ToAttachmentDto(DocumentAttachment attachment) => new(
        attachment.Id,
        attachment.FileName,
        attachment.ContentType,
        attachment.FileSizeBytes,
        attachment.CreatedAt);
}
