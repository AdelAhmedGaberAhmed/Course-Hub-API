namespace CourseHub.DataAccess.Entities;

public class RefreshToken
{
    public int RefreshTokenId { get; set; }
    public string TokenHash { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int UserId { get; set; }
    public string UserType { get; set; } = null!;
    public string? ReplacedByTokenHash { get; set; }
}
