using CourseHub.Business.DTOs;

namespace CourseHub.Business.Services.Interfaces;

public interface IAuthenticationService
{
    Task<string?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
