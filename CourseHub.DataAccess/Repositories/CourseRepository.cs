using CourseHub.DataAccess.Context;
using CourseHub.DataAccess.Entities;
using CourseHub.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CourseHub.DataAccess.Repositories;

public class CourseRepository(
    CourseHubDbContext context,
    ILogger<CourseRepository> logger) : Repository<Course>(context, logger), ICourseRepository
{
    public override async Task<IReadOnlyList<Course>> GetAllAsync(short PageNumber , short PageSize,CancellationToken cancellationToken = default)
        => await Context.Courses
            .AsNoTracking()
            .Skip((PageNumber-1)*PageSize)
            .Take(PageSize)
            .OrderBy(c => c.CourseId)
            .ToListAsync(cancellationToken);

    public Task<bool> CodeExistsAsync(string code, int? excludingCourseId = null, CancellationToken cancellationToken = default)
        => Context.Courses.AnyAsync(c => c.Code == code && c.CourseId != excludingCourseId, cancellationToken);

    public Task<bool> HasEnrollmentsAsync(int courseId, CancellationToken cancellationToken = default)
        => Context.Enrollments.AnyAsync(e => e.CourseId == courseId, cancellationToken);
}
