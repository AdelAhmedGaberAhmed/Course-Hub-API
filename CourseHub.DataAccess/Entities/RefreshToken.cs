using System.Security.Cryptography;

namespace CourseHub.DataAccess.Entities;

public class RefreshToken
{
    public int RefreshTokenId { get; set; }

    public string? TokenHash { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    public int UserId { get; set; }

    public string? UserType { get; set; }

}
