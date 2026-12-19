using CourseHub.Business.DTOs;

namespace CourseHub.Business.Services.Interfaces;

public interface IInstructorService
{
    Task<IReadOnlyList<InstructorDto>> GetAllAsync(short PageNumber ,short PageSize ,CancellationToken cancellationToken = default);
    Task<InstructorDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<InstructorDto?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<InstructorDto> CreateAsync(CreateInstructorDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(int id, UpdateInstructorDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
