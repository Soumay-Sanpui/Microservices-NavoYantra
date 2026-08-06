using AuthService.Entities;

namespace AuthService.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(ApplicationUserEntity user);
    RefreshToken GenerateRefreshToken();
}