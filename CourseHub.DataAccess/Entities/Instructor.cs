using CourseHub.DataAccess.Constant;
using CourseHub.DataAccess.Enums;

namespace CourseHub.DataAccess.Entities;

public class Instructor
{
    public int InstructorId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateOnly HireDate { get; set; }
    public decimal Salary { get; set; }
    public int? ManagerId { get; set; }
    public bool IsActive { get; set; } = true;
    public string Role { get; set; } = string.Empty;

    public string? PasswordHash { get; set; }

    public Instructor? Manager { get; set; }
    public ICollection<Instructor> Subordinates { get; set; } = [];
    public ICollection<Course> Courses { get; set; } = [];
}
