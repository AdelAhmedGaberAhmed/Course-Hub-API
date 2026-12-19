using CourseHub.DataAccess.Context;
using CourseHub.DataAccess.Entities;
using CourseHub.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CourseHub.DataAccess.Repositories;

public class InstructorRepository(
    CourseHubDbContext context,
    ILogger<InstructorRepository> logger) : Repository<Instructor>(context, logger), IInstructorRepository
{
    public override async Task<IReadOnlyList<Instructor>> GetAllAsync(short PageNumber , short PageSize , CancellationToken cancellationToken = default)
        => await Context.Instructors
            .AsNoTracking()
            .Skip((PageNumber-1)*PageSize)
            .Take(PageSize)
            .OrderBy(i => i.InstructorId)
            .ToListAsync(cancellationToken);

    public Task<bool> ExistsAsync(int instructorId, CancellationToken cancellationToken = default)
        => Context.Instructors.AnyAsync(i => i.InstructorId == instructorId, cancellationToken);

    public Task<Instructor?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => Context.Instructors.FirstOrDefaultAsync(i => i.Email == email, cancellationToken);

    public Task<bool> EmailExistsAsync(string email, int? excludingInstructorId = null, CancellationToken cancellationToken = default)
        => Context.Instructors.AnyAsync(i => i.Email == email && i.InstructorId != excludingInstructorId, cancellationToken);

    public Task<int?> GetManagerIdAsync(int instructorId, CancellationToken cancellationToken = default)
        => Context.Instructors
            .Where(i => i.InstructorId == instructorId)
            .Select(i => i.ManagerId)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<bool> HasCoursesAsync(int instructorId, CancellationToken cancellationToken = default)
        => Context.Courses.AnyAsync(c => c.InstructorId == instructorId, cancellationToken);

    public Task<bool> HasSubordinatesAsync(int instructorId, CancellationToken cancellationToken = default)
        => Context.Instructors.AnyAsync(i => i.ManagerId == instructorId, cancellationToken);

}
