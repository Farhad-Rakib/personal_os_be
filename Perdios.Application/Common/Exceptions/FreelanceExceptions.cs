namespace Perdios.Application.Common.Exceptions;

public sealed class ClientNotFoundException : AppException
{
    public ClientNotFoundException()
        : base("Client not found.", 404)
    {
    }
}

public sealed class ClientInUseException : AppException
{
    public ClientInUseException()
        : base("This client has projects or invoices and cannot be deleted.", 400)
    {
    }
}

public sealed class ProjectNotFoundException : AppException
{
    public ProjectNotFoundException()
        : base("Project not found.", 404)
    {
    }
}

public sealed class InvoiceNotFoundException : AppException
{
    public InvoiceNotFoundException()
        : base("Invoice not found.", 404)
    {
    }
}

public sealed class DuplicateInvoiceNumberException : AppException
{
    public DuplicateInvoiceNumberException(string invoiceNumber)
        : base($"Invoice number '{invoiceNumber}' is already in use.", 400)
    {
    }
}
