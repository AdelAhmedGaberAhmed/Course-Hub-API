using System.ComponentModel.DataAnnotations;

namespace CourseHub.Business.DTOs.Authentication;

public sealed record LoginRequest
{
    [Required, EmailAddress, StringLength(256)]
    public required string Email { get; init; }

    [Required, StringLength(256)]
    public required string Password { get; init; }
}
