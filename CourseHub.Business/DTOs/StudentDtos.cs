using System.ComponentModel.DataAnnotations;
using CourseHub.DataAccess.Enums;

namespace CourseHub.Business.DTOs;

/// <summary>Response model. PasswordHash is deliberately left out.</summary>
public record StudentDto
{
    public int StudentId { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public DateOnly? DateOfBirth { get; init; }
    public DateTime RegisteredAt { get; init; }
    public StudentStatus Status { get; init; }
    public string? PhoneNumber { get; init; }
    public string? Role { get; init; }
    public double? Grade { get; init; }
    public StudentProfileDto? Profile { get; init; }
}

public record CreateStudentDto
{
    [Required, StringLength(50)]
    public string FirstName { get; init; } = string.Empty;

    [Required, StringLength(50)]
    public string LastName { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required]
    public string PassWordHash { get; init; } = string.Empty;

    [Required]
    public double? Grade { get; init; }

    public DateOnly? DateOfBirth { get; init; }

    [Phone, StringLength(20)]
    public string? PhoneNumber { get; init; }

    public StudentProfileDto? Profile { get; init; }
}

public record UpdateStudentDto
{
    [Required, StringLength(50)]
    public string FirstName { get; init; } = string.Empty;

    [Required, StringLength(50)]
    public string LastName { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required]
    public double? Grade { get; init; }

    public DateOnly? DateOfBirth { get; init; }

    [Phone, StringLength(20)]
    public string? PhoneNumber { get; init; }

    public StudentProfileDto? Profile { get; init; }

    [Required]
    public StudentStatus? Status { get; init; }
}
