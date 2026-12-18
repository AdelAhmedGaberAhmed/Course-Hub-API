using System.ComponentModel.DataAnnotations;

namespace CourseHub.Business.DTOs.Authentication;

public sealed record LogoutRequest
{
    [Required]
    public required string RefreshToken { get; init; }
}
