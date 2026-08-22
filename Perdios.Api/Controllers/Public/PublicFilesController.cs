using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Perdios.Application.Common.Interfaces;

namespace Perdios.Api.Controllers.Public;

/// <summary>
/// Public, anonymous surface for serving uploaded images — see
/// PublicBlogController's remarks on why [AllowAnonymous] is explicit
/// here. Only ever reads from the "images" subFolder, never "documents"
/// (which holds private property-document attachments saved through the
/// same ILocalFileStorageService) — fileName is a single route segment,
/// so it cannot smuggle in a "../" to reach outside "images" either.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/public/files")]
public sealed class PublicFilesController : ControllerBase
{
    private static readonly FileExtensionContentTypeProvider ContentTypeProvider = new();

    private readonly ILocalFileStorageService _fileStorageService;

    public PublicFilesController(ILocalFileStorageService fileStorageService)
    {
        _fileStorageService = fileStorageService;
    }

    [HttpGet("images/{fileName}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetImage(string fileName, CancellationToken cancellationToken)
    {
        var safeFileName = Path.GetFileName(fileName);
        Stream stream;
        try
        {
            stream = await _fileStorageService.OpenReadAsync($"images/{safeFileName}", cancellationToken);
        }
        catch (FileNotFoundException)
        {
            return NotFound();
        }

        if (!ContentTypeProvider.TryGetContentType(safeFileName, out var contentType))
            contentType = "application/octet-stream";

        return File(stream, contentType);
    }
}
