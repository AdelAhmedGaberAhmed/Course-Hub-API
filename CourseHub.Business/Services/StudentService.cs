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

    public async Task<IReadOnlyList<StudentDto>> GetAllAsync(short PageNumber , short PageSize ,CancellationToken cancellationToken = default)
       {  
            logger.LogDebug("Fetching All Students ...");
        
            return (await students.GetAllAsync(PageNumber , PageSize , cancellationToken)).Select(s => s.ToDto()).ToList();
       }

       public async Task<double?> GetAvgAsync(CancellationToken cancellationToken = default)
        => await students.GetAvgAsync(cancellationToken);

  
    public async Task<StudentDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        logger.LogDebug("Fetching Student ID: {StID}",id);
        
        return (await FindAsync(id, cancellationToken)).ToDto();
    }
    public async Task<StudentDto> CreateAsync(CreateStudentDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            await ValidateAsync(dto, null, cancellationToken);

            var student = new Student { RegisteredAt = DateTime.UtcNow };
            dto.ApplyTo(student);

            await students.AddAsync(student, cancellationToken);
            await students.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Student {StudentId} created successfully", student.StudentId);
            return student.ToDto();
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (ConflictException) { throw; }
        catch (BusinessRuleException) { throw; }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to create student");
            throw;
        }
    }

    public async Task UpdateAsync(int id, UpdateStudentDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var student = await FindAsync(id, cancellationToken);
            await ValidateAsync(dto, id, cancellationToken);

            dto.ApplyTo(student);
            student.Status = dto.Status!.Value;

            await students.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Student {StudentId} updated successfully", id);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (NotFoundException) { throw; }
        catch (ConflictException) { throw; }
        catch (BusinessRuleException) { throw; }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to update student {StudentId}", id);
            throw;
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var student = await FindAsync(id, cancellationToken);

            if (await students.HasEnrollmentsAsync(id, cancellationToken))
                throw new ConflictException("The student has enrollments and cannot be deleted.");

            students.Remove(student);
            await students.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Student {StudentId} deleted successfully", id);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (NotFoundException) { throw; }
        catch (ConflictException) { throw; }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to delete student {StudentId}", id);
            throw;
        }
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

    private async Task ValidateAsync(UpdateStudentDto dto, int? studentId, CancellationToken cancellationToken)
    {
        if (dto.DateOfBirth >= DateOnly.FromDateTime(DateTime.UtcNow))
            throw new BusinessRuleException("Date of birth must be in the past.");

        if (await students.EmailExistsAsync(dto.Email.Trim(), studentId, cancellationToken))
            throw new ConflictException("Another student already uses this email.");
    }

    public async Task<IReadOnlyList<StudentDto>?> GetPassedAsync(CancellationToken cancellationToken)
    => (await students.GetPassedAsync(cancellationToken))?.Select(s=>s.ToDto()).ToList();
}
