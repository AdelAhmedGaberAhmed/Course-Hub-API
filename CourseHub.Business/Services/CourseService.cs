using CourseHub.Business.DTOs;
using CourseHub.Business.Exceptions;
using CourseHub.Business.Mappings;
using CourseHub.Business.Services.Interfaces;
using CourseHub.DataAccess.Entities;
using CourseHub.DataAccess.Enums;
using CourseHub.DataAccess.Repositories.Interfaces;
using Microsoft.Extensions.Logging;

namespace CourseHub.Business.Services;

public class CourseService(
    ICourseRepository courses,
    IInstructorRepository instructors,
    ILogger<CourseService> logger) : ICourseService
{
    public async Task<IReadOnlyList<CourseDto>> GetAllAsync(short PageNumber , short PageSize,CancellationToken cancellationToken = default)
    {
        try
        {
            logger.LogDebug("Fetching all courses");
            var result = (await courses.GetAllAsync(PageNumber,PageSize,cancellationToken)).Select(c => c.ToDto()).ToList();
            logger.LogDebug("Fetched {CourseCount} courses", result.Count);
            return result;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to fetch courses");
            throw;
        }
    }

    public async Task<CourseDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => (await FindAsync(id, cancellationToken)).ToDto();

    public async Task<CourseDto> CreateAsync(CreateCourseDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            await ValidateAsync(dto, null, cancellationToken);

            var course = new Course { CreatedAt = DateTime.UtcNow };
            dto.ApplyTo(course);

            await courses.AddAsync(course, cancellationToken);
            await courses.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Course {CourseId} created successfully", course.CourseId);
            return course.ToDto();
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
            logger.LogError(exception, "Failed to create course");
            throw;
        }
    }

    public async Task UpdateAsync(int id, UpdateCourseDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var course = await FindAsync(id, cancellationToken);
            await ValidateAsync(dto, id, cancellationToken);

            dto.ApplyTo(course);
            course.Status = dto.Status!.Value;

            if (course.Status == CourseStatus.Published)
                course.PublishedAt ??= DateTime.UtcNow;

            await courses.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Course {CourseId} updated successfully", id);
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
            logger.LogError(exception, "Failed to update course {CourseId}", id);
            throw;
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var course = await FindAsync(id, cancellationToken);

            if (await courses.HasEnrollmentsAsync(id, cancellationToken))
                throw new ConflictException("The course has enrollments and cannot be deleted.");

            courses.Remove(course);
            await courses.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Course {CourseId} deleted successfully", id);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (NotFoundException) { throw; }
        catch (ConflictException) { throw; }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to delete course {CourseId}", id);
            throw;
        }
    }

    private async Task<Course> FindAsync(int id, CancellationToken cancellationToken)
        => await courses.GetByIdAsync(id, cancellationToken)
           ?? throw new NotFoundException($"Course {id} was not found.");

    private async Task ValidateAsync(CreateCourseDto dto, int? courseId, CancellationToken cancellationToken)
    {
        if (!await instructors.ExistsAsync(dto.InstructorId!.Value, cancellationToken))
            throw new BusinessRuleException($"Instructor {dto.InstructorId} does not exist.");

        if (await courses.CodeExistsAsync(dto.Code.Trim(), courseId, cancellationToken))
            throw new ConflictException("Another course already uses this code.");
    }
}
