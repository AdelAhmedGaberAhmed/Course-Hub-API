namespace CourseHub.DataAccess.Entities;

/// <summary>One-to-one with <see cref="Student"/>. StudentId is both primary and foreign key.</summary>
public class StudentProfile
{
    public int StudentId { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public string? Bio { get; set; }
    public string? LinkedInUrl { get; set; }

    public Student Student { get; set; } = null!;
}
