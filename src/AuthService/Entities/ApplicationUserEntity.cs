using Microsoft.AspNetCore.Identity;

namespace AuthService.Entities;

public class ApplicationUserEntity : IdentityUser
{
    // scalar value will automatically result in a new column in db.
    public string FullName { get; set; } = string.Empty;

    // When datatype is another entity it represents a relationship not a column.
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}