using CourseHub.Business.DTOs;
using CourseHub.Business.Services.Interfaces;
using CourseHub.DataAccess.Constant;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseHub.Api.Controllers;
[Authorize]
[ApiController]

[Route("api/[controller]")]
[Produces("application/json")]
public class CoursesController(ICourseService service) : ControllerBase
{

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CourseDto>>> GetAll(short PageNumber ,short PageSize,CancellationToken cancellationToken)
        => Ok(await service.GetAllAsync(PageNumber,PageSize,cancellationToken));

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    [ProducesResponseType<CourseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseDto>> GetById(int id, CancellationToken cancellationToken)
    {
        if (id < 1)
            return BadRequest("Invalid course id.");

        return Ok(await service.GetByIdAsync(id, cancellationToken));
    }

    [Authorize(Roles = RoleStatus.Admin)]
    [HttpPost]
    [ProducesResponseType<CourseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CourseDto>> Create(CreateCourseDto dto, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.CourseId }, created);
    }

    [Authorize(Roles = RoleStatus.Admin)]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, UpdateCourseDto dto, CancellationToken cancellationToken)
    {
        if (id < 1)
            return BadRequest("Invalid course id.");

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
            return BadRequest("Invalid course id.");

        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
