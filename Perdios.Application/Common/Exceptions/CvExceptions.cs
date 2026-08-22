namespace Perdios.Application.Common.Exceptions;

public sealed class WorkExperienceNotFoundException : AppException
{
    public WorkExperienceNotFoundException()
        : base("Work experience entry not found.", 404)
    {
    }
}

public sealed class SkillCategoryNotFoundException : AppException
{
    public SkillCategoryNotFoundException()
        : base("Skill category not found.", 404)
    {
    }
}

public sealed class EducationEntryNotFoundException : AppException
{
    public EducationEntryNotFoundException()
        : base("Education entry not found.", 404)
    {
    }
}
