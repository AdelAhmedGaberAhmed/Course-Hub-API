using CourseHub.DataAccess.Context;
using CourseHub.DataAccess.Entities;
using CourseHub.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CourseHub.DataAccess.Repositories;

public class RefreshTokenRepository(
    CourseHubDbContext context,
    ILogger<RefreshTokenRepository> logger) : IRefreshTokenRepository
{
    public Task<RefreshToken?> GetByTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken = default)
        => context.RefreshTokens
            .AsTracking()
            .SingleOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);

    public async Task AddAsync(
        RefreshToken refreshToken,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await context.RefreshTokens.AddAsync(refreshToken, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to persist refresh token for user {UserId}", refreshToken.UserId);
            throw;
        }
    }

    public async Task UpdateAsync(
        RefreshToken refreshToken,
        CancellationToken cancellationToken = default)
    {
        try
        {
            context.RefreshTokens.Update(refreshToken);
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to update refresh token {RefreshTokenId}", refreshToken.RefreshTokenId);
            throw;
        }
    }

    public async Task RotateAsync(
        RefreshToken currentToken,
        RefreshToken replacementToken,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var revokedAt = DateTime.UtcNow;
            currentToken.RevokedAt = revokedAt;
            currentToken.ReplacedByTokenHash = replacementToken.TokenHash;

            await context.RefreshTokens.AddAsync(replacementToken, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(exception, "Failed to rotate refresh token {RefreshTokenId}", currentToken.RefreshTokenId);
            throw;
        }
    }

    public async Task RevokeAllForUserAsync(
        int userId,
        string userType,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var revokedAt = DateTime.UtcNow;
            await context.RefreshTokens
                .Where(x => x.UserId == userId &&
                            x.UserType == userType &&
                            x.RevokedAt == null)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(x => x.RevokedAt, revokedAt),
                    cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to revoke refresh tokens for user {UserId}", userId);
            throw;
        }
    }
}


