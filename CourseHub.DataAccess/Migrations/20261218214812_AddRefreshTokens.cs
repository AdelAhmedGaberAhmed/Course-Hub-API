using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourseHub.DataAccess.Migrations;

public partial class AddRefreshTokens : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF OBJECT_ID(N'[RefreshTokens]', N'U') IS NULL
            BEGIN
                CREATE TABLE [RefreshTokens] (
                    [RefreshTokenId] int NOT NULL IDENTITY,
                    [TokenHash] nvarchar(44) NOT NULL,
                    [ExpiresAt] datetime2 NOT NULL,
                    [RevokedAt] datetime2 NULL,
                    [CreatedAt] datetime2 NOT NULL,
                    [UserId] int NOT NULL,
                    [UserType] nvarchar(20) NOT NULL,
                    [ReplacedByTokenHash] nvarchar(44) NULL,
                    CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([RefreshTokenId])
                );

                CREATE UNIQUE INDEX [IX_RefreshTokens_TokenHash]
                    ON [RefreshTokens] ([TokenHash]);

                CREATE INDEX [IX_RefreshTokens_UserId_UserType]
                    ON [RefreshTokens] ([UserId], [UserType]);
            END
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "RefreshTokens");
    }
}
