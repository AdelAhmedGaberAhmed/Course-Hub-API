using CourseHub.Business.Services.Interfaces;
using CourseHub.DataAccess.Repositories.Interfaces;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;


namespace CourseHub.Business.Authentication;

public class AuthenticationService(
    IStudentRepository studentRepository,
    IInstructorRepository instructorRepository) : IAuthenticationService
{
    public async Task<string?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrEmpty(request.Password))
            return null;

        var instructor = await instructorRepository.GetByEmailAsync(request.Email.Trim(), cancellationToken);
        if (instructor is not null)
        {
            var instructorToken = CreateToken(request.Password,instructor.PasswordHash, instructor.InstructorId,instructor.Email,instructor.Role);

            if (instructorToken is not null)
                return instructorToken;
        }

        var student = await studentRepository.GetByEmailAsync(request.Email.Trim(), cancellationToken);
        return student is null
            ? null
            : CreateToken(request.Password, student.PasswordHash, student.StudentId, student.Email, student.Role);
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