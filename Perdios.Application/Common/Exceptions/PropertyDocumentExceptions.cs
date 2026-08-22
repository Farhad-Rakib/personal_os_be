namespace Perdios.Application.Common.Exceptions;

public sealed class PropertyDocumentNotFoundException : AppException
{
    public PropertyDocumentNotFoundException()
        : base("Property document not found.", 404)
    {
    }
}

public sealed class DocumentAttachmentNotFoundException : AppException
{
    public DocumentAttachmentNotFoundException()
        : base("Attachment not found.", 404)
    {
    }
}

public sealed class InvalidAttachmentException : AppException
{
    public InvalidAttachmentException(string message)
        : base(message, 400)
    {
    }
}
