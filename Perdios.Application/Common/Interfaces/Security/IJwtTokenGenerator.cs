using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces.Security;

public interface IJwtTokenGenerator
{
    string GenerateAccessToken(User user, IEnumerable<string> permissions);
    DateTime GetAccessTokenExpiryUtc();
}
