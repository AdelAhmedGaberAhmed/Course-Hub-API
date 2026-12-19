using CourseHub.Business;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CourseHub.Business.Services.Interfaces;
using Microsoft.AspNetCore.RateLimiting;
using CourseHub.Business.DTOs.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace CourseHub.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class AuthenticationController(IAuthenticationService authenticationService) : ControllerBase

   {
        [HttpPost("login")]
        [EnableRateLimiting("AuthLimiter")]
        [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<TokenResponse>> LoginAsync([FromBody] LoginRequest? request, CancellationToken cancellationToken)
        {
            if (request is null)
                return BadRequest("The login request body is required.");

            var result = await authenticationService.LoginAsync(request,cancellationToken);

            if (result is null)
                return Unauthorized("Invalid credentials");

            return Ok(result);
        }
        


          [HttpPost("refresh")]
          [EnableRateLimiting("AuthLimiter")]
          [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
          [ProducesResponseType(StatusCodes.Status401Unauthorized)]
          public async Task<ActionResult<TokenResponse>> Refresh(RefreshRequest request,CancellationToken cancellationToken)
            {
                var result = await authenticationService.RefreshAsync(request, cancellationToken);

                if (result is null)
                    return Unauthorized();

                return Ok(result);
            }

            [HttpPost("logout")]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status401Unauthorized)]
            public async Task<IActionResult> Logout(LogoutRequest request,CancellationToken cancellationToken)
            {
                var loggedOut = await authenticationService.LogoutAsync(request, cancellationToken);
                if (!loggedOut)
                    return Unauthorized();

                return Ok(new { Message = "Logged out successfully." });
            }

    }
}
