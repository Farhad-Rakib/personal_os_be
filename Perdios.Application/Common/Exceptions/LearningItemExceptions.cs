namespace Perdios.Application.Common.Exceptions;

public sealed class LearningItemNotFoundException : AppException
{
    public LearningItemNotFoundException()
        : base("Learning item not found.", 404)
    {
    }
}
