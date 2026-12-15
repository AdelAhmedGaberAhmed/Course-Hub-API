using CourseHub.DataAccess.Repositories.Interfaces;
using CourseHub.Business.Services.Interfaces;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;


namespace CourseHub.Business.Authentication;

public class AuthenticationService(IStudentRepository Student) : IAuthenticationService
{
    public async Task<String?> LoginAsync(LoginRequest request,CancellationToken cancellationToken = default)
    {
        var student = await Student.GetByEmailAsync(request.Email,cancellationToken);

        if (student is null)
            return null;

        bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password,student.PasswordHash);

        if (!isPasswordValid)
            return  null;

        var Claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier,student.StudentId.ToString()) , 
            new Claim(ClaimTypes.Email , student.Email),
            new Claim(ClaimTypes.Role , student.Role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("CourseHub-Development-Key-At-Least-32-Bytes!"));

            // This specifies the algorithm used to sign the token.
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // The token includes issuer, audience, claims, expiration, and signature.
            var token = new JwtSecurityToken(
                issuer: "CourseHub.Api",
                audience: "CourseHub.Client",
                claims: Claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds
            );

           return new JwtSecurityTokenHandler().WriteToken(token);
    }
}