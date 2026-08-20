namespace Perdios.Application.Common.Interfaces.Security;

public interface IPasswordResetTokenGenerator
{
    PasswordResetTokenGenerationResult Generate();
}
