using CourseHub.Business.DTOs;
using CourseHub.Business.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using CourseHub.DataAccess.Constant;
using Microsoft.AspNetCore.Authorization;


namespace CourseHub.Api.Controllers;

[Authorize]
[ApiController]

[Route("api/[controller]")]
[Produces("application/json")]
public class InstructorsController(IInstructorService service) : ControllerBase
{
    [Authorize(Roles = RoleStatus.Admin)]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<InstructorDto>>> GetAll(short PageNumber,short PageSize,CancellationToken cancellationToken)
        => Ok(await service.GetAllAsync(PageNumber,PageSize,cancellationToken));

    [Authorize(Roles = $"{RoleStatus.Admin},{RoleStatus.Instructor}")]
    [HttpGet("{id:int}")]
    [ProducesResponseType<InstructorDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<InstructorDto>> GetById(
        int id,
        [FromServices] IAuthorizationService authorizationService,
        CancellationToken cancellationToken)
    {
        if (id < 1)
            return BadRequest("Invalid instructor id.");

        var authResult = await authorizationService.AuthorizeAsync(
            User,
            id,
            "OwnerOrAdmin");

        if (!authResult.Succeeded)
            return Forbid();

        return Ok(await service.GetByIdAsync(id, cancellationToken));
    }

    [Authorize(Roles = RoleStatus.Admin)]
    [HttpPost]
    [ProducesResponseType<InstructorDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<InstructorDto>> Create(CreateInstructorDto dto, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.InstructorId }, created);
    }

    [Authorize(Roles = $"{RoleStatus.Admin},{RoleStatus.Instructor}")]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Update(
        int id,
        UpdateInstructorDto dto,
        [FromServices] IAuthorizationService authorizationService,
        CancellationToken cancellationToken)
    {
        if (id < 1)
            return BadRequest("Invalid instructor id.");

        var authResult = await authorizationService.AuthorizeAsync(
            User,
            id,
            "OwnerOrAdmin");

        if (!authResult.Succeeded)
            return Forbid();

        await service.UpdateAsync(id, dto, cancellationToken);
        return NoContent();
    }

    [Authorize(Roles = RoleStatus.Admin)]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (id < 1)
            return BadRequest("Invalid instructor id.");

        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
