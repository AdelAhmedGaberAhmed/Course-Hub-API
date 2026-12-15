using CourseHub.DataAccess.Entities;

namespace CourseHub.DataAccess.Repositories.Interfaces;

public interface ICourseRepository : IRepository<Course>
{
    Task<bool> CodeExistsAsync(string code, int? excludingCourseId = null, CancellationToken cancellationToken = default);
    Task<bool> HasEnrollmentsAsync(int courseId, CancellationToken cancellationToken = default);
}
