using Microsoft.AspNetCore.Identity;

namespace AuthService.Entities;

public class ApplicationUserEntity : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}