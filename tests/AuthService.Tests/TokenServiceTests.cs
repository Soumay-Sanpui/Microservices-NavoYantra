using System.IdentityModel.Tokens.Jwt;
using AuthService.Entities;
using AuthService.Options;
using AuthService.Services;
using Microsoft.Extensions.Options;

namespace AuthService.Tests;

public class TokenServiceTests
{
    [Fact]
    public void GenerateAccessToken_ReturnsAReadableJwt()
    {
        var service = CreateService();
        var user = new ApplicationUserEntity
        {
            Id = "user-1",
            Email = "asha@example.com",
            FullName = "Asha Rao"
        };

        var token = service.GenerateAccessToken(user);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        Assert.Equal("user-1", jwt.Subject);
        Assert.Equal("MicroNy", jwt.Issuer);
        Assert.Contains(jwt.Claims, claim => claim.Type == "name" && claim.Value == "Asha Rao");
    }

    [Fact]
    public void GenerateRefreshToken_SetsExpiryFromOptions()
    {
        var service = CreateService();

        var refreshToken = service.GenerateRefreshToken();

        Assert.False(string.IsNullOrWhiteSpace(refreshToken.Token));
        Assert.False(refreshToken.IsRevoked);
        Assert.True(refreshToken.ExpiresAt > refreshToken.CreatedAt);
    }

    private static TokenService CreateService()
    {
        var options = Options.Create(new JwtOptions
        {
            Issuer = "MicroNy",
            Audience = "NavoYantraClient",
            SecretKey = "SS56SaAkajva09suDSOf9usd0a2qad98y40322fsgnma385",
            AccessTokenExpirationMinutes = 15,
            RefreshTokenExpirationDays = 7
        });

        return new TokenService(options);
    }
}
