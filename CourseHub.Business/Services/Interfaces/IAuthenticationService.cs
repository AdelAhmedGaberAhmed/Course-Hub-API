using CourseHub.Business.DTOs.Authentication;

namespace CourseHub.Business.Services.Interfaces;

public interface IAuthenticationService
{
    Task<TokenResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    Task <bool> LogoutAsync(LogoutRequest request , CancellationToken cancellationToken = default);

    Task<TokenResponse?> RefreshAsync(RefreshRequest request,CancellationToken cancellationToken = default);
}
