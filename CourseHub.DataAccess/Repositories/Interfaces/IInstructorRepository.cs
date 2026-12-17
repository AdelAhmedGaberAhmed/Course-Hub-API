using CourseHub.DataAccess.Entities;

namespace CourseHub.DataAccess.Repositories.Interfaces;

public interface IInstructorRepository : IRepository<Instructor>
{
    Task<Instructor?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int instructorId, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, int? excludingInstructorId = null, CancellationToken cancellationToken = default);
    Task<int?> GetManagerIdAsync(int instructorId, CancellationToken cancellationToken = default);
    Task<bool> HasCoursesAsync(int instructorId, CancellationToken cancellationToken = default);
    Task<bool> HasSubordinatesAsync(int instructorId, CancellationToken cancellationToken = default);


}
