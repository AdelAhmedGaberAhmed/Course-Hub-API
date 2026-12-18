using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using CourseHub.Business.DTOs.Authentication;
using CourseHub.Business.Services.Interfaces;
using CourseHub.DataAccess.Constant;
using CourseHub.DataAccess.Entities;
using CourseHub.DataAccess.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace CourseHub.Business.Authentication;

public sealed class AuthenticationService(
    IStudentRepository studentRepository,
    IInstructorRepository instructorRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IConfiguration configuration,
    ILogger<AuthenticationService> logger) : IAuthenticationService
{
    private const int AccessTokenLifetimeMinutes = 15;
    private const int RefreshTokenLifetimeDays = 7;

    public async Task<TokenResponse?> LoginAsync(LoginRequest request,CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                logger.LogWarning("Login rejected because required credentials were missing");
                return null;
            }

            var email = request.Email.Trim();

            var instructor = await instructorRepository.GetByEmailAsync(email, cancellationToken);
            if (instructor is not null &&VerifyPassword(request.Password, instructor.PasswordHash))
            {
                logger.LogInformation("Instructor login succeeded");

                return await IssueTokensAsync(instructor.InstructorId,instructor.Email,instructor.Role , RoleStatus.Instructor,cancellationToken);
            }

            var student = await studentRepository.GetByEmailAsync(email, cancellationToken);
            if (student is null ||!VerifyPassword(request.Password, student.PasswordHash))
            {
                logger.LogWarning("Login rejected for unknown or invalid credentials");
                return null;
            }

            logger.LogInformation("Student login succeeded");
            return await IssueTokensAsync(student.StudentId,student.Email,student.Role,RoleStatus.Student,cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected failure while processing login");
            throw;
        }
    }

    public async Task<TokenResponse?> RefreshAsync(RefreshRequest request,CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return null;

        var tokenHash = HashRefreshToken(request.RefreshToken);
        var storedToken = await refreshTokenRepository.GetByTokenHashAsync( tokenHash, cancellationToken);

        var now = DateTime.UtcNow;
        if (storedToken is null || storedToken.ExpiresAt <= now)
        {
            return null;
        }

        if (storedToken.RevokedAt.HasValue)
        {
            logger.LogWarning("Refresh-token reuse detected for user {UserId}", storedToken.UserId); 
            await refreshTokenRepository.RevokeAllForUserAsync(storedToken.UserId,storedToken.UserType,cancellationToken);
            return null;
        }

        var user = await GetCurrentUserAsync(storedToken.UserId,storedToken.UserType,cancellationToken);

        if (user is null)
            return null;

        var (currentUserId, email, role) = user.Value;
        var accessToken = CreateAccessToken(
            currentUserId,
            email,
            role,
            storedToken.UserType);
        var rawRefreshToken = GenerateRefreshToken();

        var replacementToken = new RefreshToken
        {
            TokenHash = HashRefreshToken(rawRefreshToken),
            ExpiresAt = now.AddDays(RefreshTokenLifetimeDays),
            CreatedAt = now,
            UserId = storedToken.UserId,
            UserType = storedToken.UserType
        };

        await refreshTokenRepository.RotateAsync(storedToken,replacementToken,cancellationToken);

        logger.LogInformation("Refresh token rotated for {UserType} {UserId}",storedToken.UserType,storedToken.UserId);

        return new TokenResponse(accessToken, rawRefreshToken);
    }

    public async Task<bool> LogoutAsync(LogoutRequest request,CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return false;

        var tokenHash = HashRefreshToken(request.RefreshToken);
        var storedToken = await refreshTokenRepository.GetByTokenHashAsync(tokenHash,cancellationToken);

        if (storedToken is null ||
            storedToken.RevokedAt.HasValue)
        {
            return false;
        }

        await refreshTokenRepository.RevokeAllForUserAsync(storedToken.UserId,storedToken.UserType,cancellationToken);

        logger.LogInformation("Refresh tokens revoked for {UserType} {UserId}",storedToken.UserType,storedToken.UserId);
        return true;
    }

    private async Task<TokenResponse> IssueTokensAsync(
        int userId,
        string email,
        string? role,
        string userType,
        CancellationToken cancellationToken)
    {
        var accessToken = CreateAccessToken(userId, email, role, userType);
        var rawRefreshToken = GenerateRefreshToken();
        var refreshToken = new RefreshToken
        {
            TokenHash = HashRefreshToken(rawRefreshToken),
            ExpiresAt = DateTime.UtcNow.AddDays(RefreshTokenLifetimeDays),
            CreatedAt = DateTime.UtcNow,
            UserId = userId,
            UserType = userType
        };

        await refreshTokenRepository.AddAsync(refreshToken, cancellationToken);

        return new TokenResponse(accessToken, rawRefreshToken);
    }

    private async Task<(int UserId, string Email, string? Role)?> GetCurrentUserAsync(int userId,string userType,CancellationToken cancellationToken)
    {
        if (userType == RoleStatus.Instructor)
        {
            var instructor = await instructorRepository.GetByIdAsync(userId, cancellationToken);
            return instructor is null ? null: (instructor.InstructorId, instructor.Email, instructor.Role);
        }

        if (userType == RoleStatus.Student)
        {
            var student = await studentRepository.GetByIdAsync(userId, cancellationToken);
            return student is null ? null: (student.StudentId, student.Email, student.Role);
        }

        logger.LogWarning("Refresh token contains unsupported user type {UserType}", userType);
        return null;
    }

    private string CreateAccessToken(int userId,string email,string? role,string userType)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Email, email),
            new("user_type", userType)
        };

        if (!string.IsNullOrWhiteSpace(role))
            claims.Add(new Claim(ClaimTypes.Role, role.Trim()));

        var issuer = configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("Jwt:Issuer is missing.");
        var audience = configuration["Jwt:Audience"] ?? throw new InvalidOperationException("Jwt:Audience is missing.");
        var signingKey = configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is missing.");

        var credentials = new SigningCredentials( new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)), SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(AccessTokenLifetimeMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static bool VerifyPassword(string password, string? passwordHash)
        => !string.IsNullOrWhiteSpace(passwordHash) && BCrypt.Net.BCrypt.Verify(password, passwordHash);

    private static string GenerateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes);
    }

    private static string HashRefreshToken(string refreshToken)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken));
        return Convert.ToBase64String(hash);
    }
}
