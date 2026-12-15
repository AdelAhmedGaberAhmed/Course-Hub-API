using CourseHub.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CourseHub.DataAccess.Configurations;

public class StudentProfileConfiguration : IEntityTypeConfiguration<StudentProfile>
{
    public void Configure(EntityTypeBuilder<StudentProfile> builder)
    {
        builder.ToTable("StudentProfiles");
        builder.HasKey(p => p.StudentId);

        builder.Property(p => p.Address).HasMaxLength(200);
        builder.Property(p => p.City).HasMaxLength(100);
        builder.Property(p => p.Country).HasMaxLength(100);
        builder.Property(p => p.Bio).HasMaxLength(1000);
        builder.Property(p => p.LinkedInUrl).HasMaxLength(300);

        // One-to-one: a profile cannot exist without its student.
        builder.HasOne(p => p.Student)
            .WithOne(s => s.Profile)
            .HasForeignKey<StudentProfile>(p => p.StudentId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_StudentProfiles_Students");
    }
}
