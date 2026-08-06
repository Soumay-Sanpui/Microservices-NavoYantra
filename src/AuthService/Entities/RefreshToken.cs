namespace AuthService.Entities;

public class RefreshToken
{
    public Guid Id { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime? RevokedAt { get; set; }
    public string? ReplacedByToken { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty; // real column in db upto here.
    public ApplicationUserEntity User { get; set; } = null!; // only for c# navigation no real column in db.
}