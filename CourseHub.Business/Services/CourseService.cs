using CourseHub.Business.DTOs;
using CourseHub.Business.Exceptions;
using CourseHub.Business.Mappings;
using CourseHub.Business.Services.Interfaces;
using CourseHub.DataAccess.Entities;
using CourseHub.DataAccess.Enums;
using CourseHub.DataAccess.Repositories.Interfaces;

namespace CourseHub.Business.Services;

public class CourseService(ICourseRepository courses, IInstructorRepository instructors) : ICourseService
{
    public async Task<IReadOnlyList<CourseDto>> GetAllAsync(CancellationToken cancellationToken = default)
        => (await courses.GetAllAsync(cancellationToken)).Select(c => c.ToDto()).ToList();

    public async Task<CourseDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => (await FindAsync(id, cancellationToken)).ToDto();

    public async Task<CourseDto> CreateAsync(CreateCourseDto dto, CancellationToken cancellationToken = default)
    {
        await ValidateAsync(dto, null, cancellationToken);

        var course = new Course { CreatedAt = DateTime.UtcNow };
        dto.ApplyTo(course);

        await courses.AddAsync(course, cancellationToken);
        await courses.SaveChangesAsync(cancellationToken);

        return course.ToDto();
    }

    public async Task UpdateAsync(int id, UpdateCourseDto dto, CancellationToken cancellationToken = default)
    {
        var course = await FindAsync(id, cancellationToken);
        await ValidateAsync(dto, id, cancellationToken);

        dto.ApplyTo(course);
        course.Status = dto.Status!.Value;

        // Records the first time the course was published.
        if (course.Status == CourseStatus.Published)
            course.PublishedAt ??= DateTime.UtcNow;

        await courses.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var course = await FindAsync(id, cancellationToken);

        if (await courses.HasEnrollmentsAsync(id, cancellationToken))
            throw new ConflictException("The course has enrollments and cannot be deleted.");

        courses.Remove(course);
        await courses.SaveChangesAsync(cancellationToken);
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
