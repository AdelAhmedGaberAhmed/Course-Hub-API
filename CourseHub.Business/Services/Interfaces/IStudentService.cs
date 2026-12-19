using CourseHub.Business.DTOs;
using CourseHub.DataAccess.Entities;

namespace CourseHub.Business.Services.Interfaces;

public interface IStudentService
{
    Task<IReadOnlyList<StudentDto>> GetAllAsync(short PageNumber ,short PageSize, CancellationToken cancellationToken = default);
    Task<StudentDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<StudentDto> CreateAsync(CreateStudentDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(int id, UpdateStudentDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task <IReadOnlyList<StudentDto>?>GetPassedAsync(CancellationToken cancellationToken = default);
    Task <double?> GetAvgAsync(CancellationToken cancellationToken = default);

}


