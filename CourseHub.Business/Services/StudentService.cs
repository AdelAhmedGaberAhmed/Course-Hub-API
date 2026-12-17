using CourseHub.Business.DTOs;
using CourseHub.Business.Exceptions;
using CourseHub.Business.Mappings;
using CourseHub.Business.Services.Interfaces;
using CourseHub.DataAccess.Entities;
using CourseHub.DataAccess.Repositories.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CourseHub.Business.Services;

public class StudentService(IStudentRepository students , ILogger<StudentService> logger) : IStudentService
{
    public async Task<IReadOnlyList<StudentDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {  
            logger.LogDebug("Fetching All Students ...");
        
            return (await students.GetAllAsync(cancellationToken)).Select(s => s.ToDto()).ToList();
       }

       public async Task <double?> GetAvgAsync(CancellationToken cancellationToken = default)
        => await students.GetAvgAsync();

  
    public async Task<StudentDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        logger.LogDebug("Fetching Student ID: {StID}",id);
        
        return (await FindAsync(id, cancellationToken)).ToDto();
    }
    public async Task<StudentDto> CreateAsync(CreateStudentDto dto, CancellationToken cancellationToken = default)
    {
        await ValidateAsync(dto, null, cancellationToken);

        var student = new Student { RegisteredAt = DateTime.UtcNow };
        dto.ApplyTo(student);

        await students.AddAsync(student, cancellationToken);
        await students.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Studnet With ID:{studentID} Created successfully.",student.StudentId);

        return student.ToDto();
    }

    public async Task UpdateAsync(int id, UpdateStudentDto dto, CancellationToken cancellationToken = default)
    {
        var student = await FindAsync(id, cancellationToken);
        await ValidateAsync(dto, id, cancellationToken);

        dto.ApplyTo(student);
        student.Status = dto.Status!.Value;

        await students.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var student = await FindAsync(id, cancellationToken);

        if (await students.HasEnrollmentsAsync(id, cancellationToken))
            throw new ConflictException("The student has enrollments and cannot be deleted.");

        students.Remove(student);
        await students.SaveChangesAsync(cancellationToken);
    }

    private async Task<Student> FindAsync(int id, CancellationToken cancellationToken)
        => await students.GetByIdAsync(id, cancellationToken)
           ?? throw new NotFoundException($"Student {id} was not found.");

    private async Task ValidateAsync(CreateStudentDto dto, int? studentId, CancellationToken cancellationToken)
    {
        if (dto.DateOfBirth >= DateOnly.FromDateTime(DateTime.UtcNow))
            throw new BusinessRuleException("Date of birth must be in the past.");

        if (await students.EmailExistsAsync(dto.Email.Trim(), studentId, cancellationToken))
            throw new ConflictException("Another student already uses this email.");
    }

    public async Task<IReadOnlyList<StudentDto>?> GetPassedAsync(CancellationToken cancellationToken)
    => (await students.GetPassedAsync(cancellationToken))?.Select(s=>s.ToDto()).ToList();
}
