using CourseHub.DataAccess.Context;
using CourseHub.DataAccess.Entities;
using CourseHub.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CourseHub.DataAccess.Repositories;

public class CourseRepository(CourseHubDbContext context) : Repository<Course>(context), ICourseRepository
{
    public override async Task<IReadOnlyList<Course>> GetAllAsync(CancellationToken cancellationToken = default)
        => await Context.Courses
            .AsNoTracking()
            .OrderBy(c => c.CourseId)
            .ToListAsync(cancellationToken);

    public Task<bool> CodeExistsAsync(string code, int? excludingCourseId = null, CancellationToken cancellationToken = default)
        => Context.Courses.AnyAsync(c => c.Code == code && c.CourseId != excludingCourseId, cancellationToken);

    public Task<bool> HasEnrollmentsAsync(int courseId, CancellationToken cancellationToken = default)
        => Context.Enrollments.AnyAsync(e => e.CourseId == courseId, cancellationToken);
}
