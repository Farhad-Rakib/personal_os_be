namespace Perdios.Application.Common.Interfaces.Security;

public interface IRefreshTokenGenerator
{
    RefreshTokenGenerationResult Generate();
}
