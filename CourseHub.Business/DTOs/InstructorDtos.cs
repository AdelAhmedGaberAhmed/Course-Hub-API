using System.ComponentModel.DataAnnotations;
using CourseHub.DataAccess.Constant;

namespace CourseHub.Business.DTOs;

/// <summary>Response model. PasswordHash is deliberately left out.</summary>
public record InstructorDto
{
    public int InstructorId { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public DateOnly HireDate { get; init; }
    public decimal Salary { get; init; }
    public int? ManagerId { get; init; }
    public string? Role {get;set;}
    public bool IsActive { get; init; }
}

public record CreateInstructorDto
{
    [Required, StringLength(50)]
    public string FirstName { get; init; } = string.Empty;

    [Required, StringLength(50)]
    public string LastName { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required]
    public string PassWordHash { get; init;  } = string.Empty; 

    [Required]
    public DateOnly? HireDate { get; init; }

    [Required, Range(0d, 10_000_000d)]
    public decimal? Salary { get; init; }

    [Range(1, int.MaxValue)]
    public int? ManagerId { get; init; }

    [MaxLength(50)]
    public string? Role { get; init; }
}

public record UpdateInstructorDto
{
    [Required, StringLength(50)]
    public string FirstName { get; init; } = string.Empty;

    [Required, StringLength(50)]
    public string LastName { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required]
    public DateOnly? HireDate { get; init; }

    [Required, Range(0d, 10_000_000d)]
    public decimal? Salary { get; init; }

    [Range(1, int.MaxValue)]
    public int? ManagerId { get; init; }

    [MaxLength(50)]
    public string? Role { get; init; }

    [Required]
    public bool? IsActive { get; init; }
}
