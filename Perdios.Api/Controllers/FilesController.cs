using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Perdios.Api.Common;
using Perdios.Application.Common.Configuration;
using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Files.Dtos;

namespace Perdios.Api.Controllers;

/// <summary>
/// Generic authenticated image upload used by rich-content editors (blog
/// posts, about page, profile avatar). Saves under the "images" subFolder
/// so the anonymous PublicFilesController can safely expose that one
/// subFolder without touching "documents", which holds private property
/// documents saved via the same ILocalFileStorageService.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class FilesController : ControllerBase
{
    private static readonly HashSet<string> AllowedImageContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/png", "image/jpeg", "image/webp", "image/gif"
    };

    private readonly ILocalFileStorageService _fileStorageService;
    private readonly StorageOptions _storageOptions;

    public FilesController(ILocalFileStorageService fileStorageService, IOptions<StorageOptions> storageOptions)
    {
        _fileStorageService = fileStorageService;
        _storageOptions = storageOptions.Value;
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ApiResponse<UploadFileResultDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Upload(IFormFile file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            throw new InvalidImageFileException("No file was provided.");

        if (!AllowedImageContentTypes.Contains(file.ContentType))
        {
            throw new InvalidImageFileException(
                $"Unsupported file type. Allowed types: {string.Join(", ", AllowedImageContentTypes)}.");
        }

        var maxBytes = _storageOptions.MaxFileSizeMb * 1024L * 1024L;
        if (file.Length > maxBytes)
            throw new InvalidImageFileException($"File exceeds the maximum size of {_storageOptions.MaxFileSizeMb} MB.");

        await using var stream = file.OpenReadStream();
        var storagePath = await _fileStorageService.SaveAsync(stream, file.FileName, "images", cancellationToken);

        var url = $"{Request.Scheme}://{Request.Host}/api/v1/public/files/{storagePath}";
        var result = new UploadFileResultDto(url, Path.GetFileName(storagePath));

        return Ok(ApiResponse<UploadFileResultDto>.SuccessResponse(result, "File uploaded successfully"));
    }
}
