using Fit.Domain.Entities;

namespace FIt.Application.Interfaces
{
    public interface ITokenService
    {
        (string accessToken, string refreshToken) GenerateTokens(User user);
    }
}
