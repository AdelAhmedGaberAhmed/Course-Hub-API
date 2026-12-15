using CourseHub.DataAccess.Enums;

namespace CourseHub.DataAccess.Entities;

public class Enrollment
{
    public int EnrollmentId { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public DateTime? CompletionDate { get; set; }
    public decimal ProgressPercent { get; set; }
    public decimal? FinalGrade { get; set; }
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;

    public Student Student { get; set; } = null!;
    public Course Course { get; set; } = null!;
}
