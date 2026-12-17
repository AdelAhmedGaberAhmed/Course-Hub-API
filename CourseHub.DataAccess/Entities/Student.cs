using CourseHub.DataAccess.Enums;
using CourseHub.DataAccess.Constant;

namespace CourseHub.DataAccess.Entities;

public class Student
{
    public int StudentId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    public DateTime RegisteredAt { get; set; }
    public StudentStatus Status { get; set; } = StudentStatus.Active;
    public string? PhoneNumber { get; set; }

    public double? Grade { get; set; }

    public  string Role { get; set; } = RoleStatus.Student  ;

    public string? PasswordHash { get; set; }

    public StudentProfile? Profile { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = [];
}
