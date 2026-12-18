namespace CourseHub.Business.DTOs.Authentication;

public sealed record TokenResponse(string AccessToken, string RefreshToken);
