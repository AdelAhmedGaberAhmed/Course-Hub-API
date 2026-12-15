using CourseHub.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CourseHub.DataAccess.Configurations;

public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        builder.ToTable("Enrollments");
        builder.HasKey(e => e.EnrollmentId);

        builder.Property(e => e.ProgressPercent).HasPrecision(5, 2);
        builder.Property(e => e.FinalGrade).HasPrecision(5, 2);
        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.EnrollmentDate).HasDefaultValueSql("SYSUTCDATETIME()");

        // Restrict keeps enrollment history: students and courses in use cannot be deleted.
        builder.HasOne(e => e.Student)
            .WithMany(s => s.Enrollments)
            .HasForeignKey(e => e.StudentId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Enrollments_Students");

        builder.HasOne(e => e.Course)
            .WithMany(c => c.Enrollments)
            .HasForeignKey(e => e.CourseId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Enrollments_Courses");
    }
}
