using CourseHub.Business.DTOs;

namespace CourseHub.Business.Services.Interfaces;

public interface ICourseService
{
    Task<IReadOnlyList<CourseDto>> GetAllAsync(short PageNumber ,short PageSize , CancellationToken cancellationToken = default);
    Task<CourseDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<CourseDto> CreateAsync(CreateCourseDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(int id, UpdateCourseDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
