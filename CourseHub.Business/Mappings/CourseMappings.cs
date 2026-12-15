using CourseHub.Business.DTOs;
using CourseHub.DataAccess.Entities;

namespace CourseHub.Business.Mappings;

internal static class CourseMappings
{
    public static CourseDto ToDto(this Course course) => new()
    {
        CourseId = course.CourseId,
        Title = course.Title,
        Code = course.Code,
        Description = course.Description,
        Price = course.Price,
        Level = course.Level,
        DurationHours = course.DurationHours,
        CreatedAt = course.CreatedAt,
        PublishedAt = course.PublishedAt,
        Status = course.Status,
        InstructorId = course.InstructorId
    };

    public static void ApplyTo(this CreateCourseDto dto, Course course)
    {
        course.Title = dto.Title.Trim();
        course.Code = dto.Code.Trim();
        course.Description = dto.Description;
        course.Price = dto.Price!.Value;
        course.Level = dto.Level!.Value;
        course.DurationHours = dto.DurationHours!.Value;
        course.InstructorId = dto.InstructorId!.Value;
    }
}
