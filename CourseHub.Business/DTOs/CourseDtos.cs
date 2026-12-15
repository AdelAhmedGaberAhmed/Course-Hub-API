using System.ComponentModel.DataAnnotations;
using CourseHub.DataAccess.Enums;

namespace CourseHub.Business.DTOs;

public record CourseDto
{
    public int CourseId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Code { get; init; } = string.Empty;
    public string? Description { get; init; }
    public decimal Price { get; init; }
    public CourseLevel Level { get; init; }
    public int DurationHours { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? PublishedAt { get; init; }
    public CourseStatus Status { get; init; }
    public int InstructorId { get; init; }
}

public record CreateCourseDto
{
    [Required, StringLength(200)]
    public string Title { get; init; } = string.Empty;

    [Required, StringLength(20)]
    public string Code { get; init; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; init; }

    [Required, Range(0d, 1_000_000d)]
    public decimal? Price { get; init; }

    [Required]
    public CourseLevel? Level { get; init; }

    [Required, Range(1, 10_000)]
    public int? DurationHours { get; init; }

    [Required, Range(1, int.MaxValue)]
    public int? InstructorId { get; init; }
}

public record UpdateCourseDto : CreateCourseDto
{
    [Required]
    public CourseStatus? Status { get; init; }
}
