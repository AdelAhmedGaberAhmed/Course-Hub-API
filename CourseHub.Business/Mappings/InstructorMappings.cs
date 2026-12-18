using CourseHub.Business.DTOs;
using CourseHub.DataAccess.Constant;
using CourseHub.DataAccess.Entities;

namespace CourseHub.Business.Mappings;

internal static class InstructorMappings
{
    public static InstructorDto ToDto(this Instructor instructor) => new()
    {
        InstructorId = instructor.InstructorId,
        FirstName = instructor.FirstName,
        LastName = instructor.LastName,
        Email = instructor.Email,
        HireDate = instructor.HireDate,
        Salary = instructor.Salary,
        ManagerId = instructor.ManagerId,
        Role = instructor.Role,
        IsActive = instructor.IsActive
    };

    public static void ApplyTo(this CreateInstructorDto dto, Instructor instructor)
    {
        instructor.FirstName = dto.FirstName.Trim();
        instructor.LastName = dto.LastName.Trim();
        instructor.Email = dto.Email.Trim();
        instructor.PasswordHash =BCrypt.Net.BCrypt.HashPassword( dto.PassWordHash.Trim());
        instructor.HireDate = dto.HireDate!.Value;
        instructor.Salary = dto.Salary!.Value;
        instructor.ManagerId = dto.ManagerId;
        if (!string.IsNullOrWhiteSpace(dto.Role))
        {
            instructor.Role = dto.Role.Trim();
        }
        else if (string.IsNullOrWhiteSpace(instructor.Role))
        {
            instructor.Role = RoleStatus.Instructor;
        }
    }

    public static void ApplyTo(this UpdateInstructorDto dto, Instructor instructor)
    {
        instructor.FirstName = dto.FirstName.Trim();
        instructor.LastName = dto.LastName.Trim();
        instructor.Email = dto.Email.Trim();
        instructor.HireDate = dto.HireDate!.Value;
        instructor.Salary = dto.Salary!.Value;
        instructor.ManagerId = dto.ManagerId;

        if (!string.IsNullOrWhiteSpace(dto.Role))
            instructor.Role = dto.Role.Trim();
    }
}
