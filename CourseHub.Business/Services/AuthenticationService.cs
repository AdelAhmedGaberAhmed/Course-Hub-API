using CourseHub.Business.Services.Interfaces;
using CourseHub.DataAccess.Repositories.Interfaces;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using CourseHub.Business.DTOs.Authentication;
using Microsoft.Extensions.Logging;


namespace CourseHub.Business.Authentication;

public class AuthenticationService(
    IStudentRepository studentRepository,
    IInstructorRepository instructorRepository,
    ILogger<AuthenticationService> logger) : IAuthenticationService
{
    public async Task<string?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrEmpty(request.Password))
            {
                logger.LogWarning("Login rejected because the request was missing required credentials");
                return null;
            }

            var instructor = await instructorRepository.GetByEmailAsync(request.Email.Trim(), cancellationToken);
            if (instructor is not null)
            {
                var instructorToken = CreateToken(request.Password, instructor.PasswordHash, instructor.InstructorId, instructor.Email, instructor.Role);

                if (instructorToken is not null)
                {
                    logger.LogInformation("Instructor login succeeded");
                    return instructorToken;
                }
            }

            var student = await studentRepository.GetByEmailAsync(request.Email.Trim(), cancellationToken);
            if (student is null)
            {
                logger.LogWarning("Login rejected for unknown or invalid credentials");
                return null;
            }

            var studentToken = CreateToken(request.Password, student.PasswordHash, student.StudentId, student.Email, student.Role);
            if (studentToken is null)
            {
                logger.LogWarning("Login rejected for unknown or invalid credentials");
                return null;
            }

            logger.LogInformation("Student login succeeded");
            return studentToken;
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

    private static string? CreateToken(string password, string? passwordHash, int id, string email, string? role)
    {
        if (string.IsNullOrWhiteSpace(passwordHash) || !BCrypt.Net.BCrypt.Verify(password, passwordHash))
            return null;

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, id.ToString()),
            new(ClaimTypes.Email, email)
        };

        if (!string.IsNullOrWhiteSpace(role))
            claims.Add(new Claim(ClaimTypes.Role, role.Trim()));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("CourseHub-Development-Key-At-Least-32-Bytes!"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: "CourseHub.Api",
            audience: "CourseHub.Client",
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}