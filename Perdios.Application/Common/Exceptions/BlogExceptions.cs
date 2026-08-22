namespace Perdios.Application.Common.Exceptions;

public sealed class BlogPostNotFoundException : AppException
{
    public BlogPostNotFoundException()
        : base("Blog post not found.", 404)
    {
    }
}

public sealed class DuplicateSlugException : AppException
{
    public DuplicateSlugException(string slug)
        : base($"Slug '{slug}' is already in use.", 400)
    {
    }
}

public sealed class PortfolioProjectNotFoundException : AppException
{
    public PortfolioProjectNotFoundException()
        : base("Portfolio project not found.", 404)
    {
    }
}
