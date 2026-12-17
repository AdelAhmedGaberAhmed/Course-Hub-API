using CourseHub.DataAccess.Entities;

namespace CourseHub.DataAccess.Repositories.Interfaces;

public interface IStudentRepository : IRepository<Student>
{
    Task<bool> EmailExistsAsync(string email, int? excludingStudentId = null, CancellationToken cancellationToken = default);
    Task<bool> HasEnrollmentsAsync(int studentId, CancellationToken cancellationToken = default);

    Task<Student?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Student>?> GetPassedAsync(CancellationToken cancellationToken = default);
    
    Task <double?> GetAvgAsync(CancellationToken cancellationToken = default);
}
