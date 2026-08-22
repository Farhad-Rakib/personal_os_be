namespace Perdios.Application.Common.Exceptions;

public sealed class FinanceCategoryNotFoundException : AppException
{
    public FinanceCategoryNotFoundException()
        : base("Finance category not found.", 404)
    {
    }
}

public sealed class FinanceCategoryInUseException : AppException
{
    public FinanceCategoryInUseException()
        : base("This category is used by existing transactions or recurring templates and cannot be deleted.", 400)
    {
    }
}

public sealed class FinanceTransactionNotFoundException : AppException
{
    public FinanceTransactionNotFoundException()
        : base("Transaction not found.", 404)
    {
    }
}

public sealed class RecurringTransactionTemplateNotFoundException : AppException
{
    public RecurringTransactionTemplateNotFoundException()
        : base("Recurring transaction template not found.", 404)
    {
    }
}
