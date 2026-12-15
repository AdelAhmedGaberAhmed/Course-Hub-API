using CourseHub.Business;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CourseHub.Business.Services.Interfaces;
using CourseHub.Business.DTOs;

namespace CourseHub.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class AuthenticationController(IAuthenticationService authenticationService) : ControllerBase

   {
        [HttpPost("login")]
        [ProducesResponseType(typeof(StudentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<StudentDto>> LoginAsync([FromBody] LoginRequest request,CancellationToken cancellationToken)
        {
                var token = await authenticationService.LoginAsync(request,cancellationToken);

            if (token is null)
                return Unauthorized("Invalid credentials");

            return Ok(new{ token });
            }


    }
}
