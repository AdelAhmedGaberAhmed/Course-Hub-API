using CourseHub.Business.DTOs;
using CourseHub.Business.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CourseHub.DataAccess.Constant;
namespace CourseHub.Api.Controllers;

[Authorize]
[ApiController]

[Route("api/[controller]")]
[Produces("application/json")]
public class StudentsController(IStudentService service) : ControllerBase
{
    [Authorize(Roles = RoleStatus.Admin)]
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<StudentDto>>> GetAll(short PageNumber , short PageSize,CancellationToken cancellationToken)
        => Ok(await service.GetAllAsync(PageNumber , PageSize,cancellationToken));

    [AllowAnonymous]
    [HttpGet("Passed")]
    public async Task<ActionResult<IReadOnlyList<StudentDto>>> GetPassed(CancellationToken cancellationToken)
        => Ok(await service.GetPassedAsync(cancellationToken));

    [Authorize(Roles = $"{RoleStatus.Admin},{RoleStatus.Student}")]
    [HttpGet("{id:int}")]
    [ProducesResponseType<StudentDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<StudentDto>> GetById(
        int id, 
        [FromServices] IAuthorizationService authorizationService,
        CancellationToken cancellationToken)
    {
        if (id < 1)
            return BadRequest("Invalid student id.");

        var authResult = await authorizationService.AuthorizeAsync(User,id,"OwnerOrAdmin");

        if (!authResult.Succeeded)
            return Forbid(); // 403


        return Ok(await service.GetByIdAsync(id, cancellationToken));
    }

    [Authorize(Roles = RoleStatus.Admin)]
    [HttpPost]
    [ProducesResponseType<StudentDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StudentDto>> Create(CreateStudentDto dto, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.StudentId }, created);
    }

    [Authorize(Roles = $"{RoleStatus.Admin},{RoleStatus.Student}")]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Update(
        int id,
        UpdateStudentDto dto,
        [FromServices] IAuthorizationService authorizationService,
        CancellationToken cancellationToken)
    {
        if (id < 1)
            return BadRequest("Invalid student id.");

        var authResult = await authorizationService.AuthorizeAsync(User, id,"OwnerOrAdmin");

        if (!authResult.Succeeded)
            return Forbid();

        await service.UpdateAsync(id, dto, cancellationToken);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpGet("Avg")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<double?> GetAvgAsync(CancellationToken cancellationToken)
        => await service.GetAvgAsync(cancellationToken);

    [Authorize(Roles = RoleStatus.Admin)]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (id < 1)
            return BadRequest("Invalid student id.");

        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

  
}
