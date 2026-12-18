using CourseHub.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CourseHub.DataAccess.Configurations;

public class RefreshTokenConfiguration: IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.HasKey(x => x.RefreshTokenId);

        builder.Property(x => x.TokenHash)
            .IsRequired()
            .HasMaxLength(44);

        builder.HasIndex(x => x.TokenHash)
            .IsUnique();

        builder.Property(x => x.UserType)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(x => x.ReplacedByTokenHash)
            .HasMaxLength(44);

        builder.Property(x => x.ExpiresAt)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => new { x.UserId, x.UserType });
    }
}