namespace Perdios.Application.Common;

/// <summary>
/// The upload allow-list for document attachments — a self-hosted
/// upload surface only accepts a small, fixed set of file types.
/// </summary>
public static class AllowedAttachmentTypes
{
    public static readonly string[] Extensions = [".pdf", ".png", ".jpg", ".jpeg"];

    public static readonly string[] ContentTypes = ["application/pdf", "image/png", "image/jpeg"];

    public static bool IsAllowed(string fileName, string contentType)
    {
        var extension = Path.GetExtension(fileName);
        return Extensions.Contains(extension, StringComparer.OrdinalIgnoreCase)
            && ContentTypes.Contains(contentType, StringComparer.OrdinalIgnoreCase);
    }
}
