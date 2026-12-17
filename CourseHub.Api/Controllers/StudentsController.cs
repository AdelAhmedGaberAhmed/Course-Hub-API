using CourseHub.Business.DTOs;
using CourseHub.Business.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CourseHub.DataAccess.Constant;
using System.Security.Claims;


namespace CourseHub.Api.Controllers;

[Authorize]
[ApiController]

[Route("api/[controller]")]
[Produces("application/json")]
public class StudentsController(IStudentService service) : ControllerBase
{
    [Authorize(Roles = $"{RoleStatus.Admin}")]
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<StudentDto>>> GetAll(CancellationToken cancellationToken)
        => Ok(await service.GetAllAsync(cancellationToken));



    [AllowAnonymous]
    [HttpGet("Passed")]
    public async Task<ActionResult<IReadOnlyList<StudentDto>>> GetPassed(CancellationToken cancellationToken)
    => Ok( await service.GetPassedAsync(cancellationToken));

    [Authorize(Roles = $"{RoleStatus.Admin},{RoleStatus.Student}")]
    [HttpGet("{id:int}")]
    [ProducesResponseType<StudentDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<StudentDto>> GetById(int id, CancellationToken cancellationToken)
    {
            if (id < 1)
               return BadRequest("Invalid student id.");

            if (User.IsInRole(RoleStatus.Admin))
            {
                var adminStudent = await service.GetByIdAsync(id, cancellationToken);
                return Ok(adminStudent);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userId, out var authenticatedStudentId) || authenticatedStudentId != id)
                return Forbid();

            var student = await service.GetByIdAsync(id, cancellationToken);

            return Ok(student);

    }


    [Authorize(Roles = $"{RoleStatus.Admin} , {RoleStatus.Student}")]
    [HttpPost]
    [ProducesResponseType<StudentDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]    
    public async Task<ActionResult<StudentDto>> Create(CreateStudentDto dto, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.StudentId }, created);
    }

    [Authorize(Roles = $"{RoleStatus.Admin} , {RoleStatus.Student}")]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, UpdateStudentDto dto, CancellationToken cancellationToken)
    {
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
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
