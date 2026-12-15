using System.ComponentModel.DataAnnotations;

namespace CourseHub.Business.DTOs;

public record StudentProfileDto
{
    [StringLength(200)]
    public string? Address { get; init; }

    [StringLength(100)]
    public string? City { get; init; }

    [StringLength(100)]
    public string? Country { get; init; }

    [StringLength(1000)]
    public string? Bio { get; init; }

    [Url, StringLength(300)]
    public string? LinkedInUrl { get; init; }
}
