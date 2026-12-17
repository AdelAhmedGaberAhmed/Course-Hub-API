using CourseHub.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CourseHub.DataAccess.Configurations;

public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
{
    public void Configure(EntityTypeBuilder<Instructor> builder)
    {
        builder.ToTable("Instructors");
        builder.HasKey(i => i.InstructorId);

        builder.Property(i => i.FirstName).HasMaxLength(50).IsRequired();
        builder.Property(i => i.LastName).HasMaxLength(50).IsRequired();
        builder.Property(i => i.Email).HasMaxLength(256).IsRequired();
        builder.Property(i => i.Role).HasMaxLength(50).IsRequired();
        builder.Property(i => i.Salary).HasPrecision(18, 2);
        builder.Property(i => i.PasswordHash).HasMaxLength(256);

        builder.HasIndex(i => i.Email).IsUnique();

        // Self-referencing relationship: an instructor may report to another instructor.
        builder.HasOne(i => i.Manager)
            .WithMany(i => i.Subordinates)
            .HasForeignKey(i => i.ManagerId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Instructors_Manager");
    }
}
