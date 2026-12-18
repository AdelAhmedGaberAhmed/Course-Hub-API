using CourseHub.Business.DTOs.Authentication;

namespace CourseHub.Business.Services.Interfaces;

public interface IAuthenticationService
{
    Task<string?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
