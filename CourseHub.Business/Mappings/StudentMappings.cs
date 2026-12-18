using CourseHub.Business.DTOs;
using CourseHub.DataAccess.Entities;

namespace CourseHub.Business.Mappings;

internal static class StudentMappings
{
    public static StudentDto ToDto(this Student student) => new()
    {
        StudentId = student.StudentId,
        FirstName = student.FirstName,
        LastName = student.LastName,
        Email = student.Email,
        DateOfBirth = student.DateOfBirth,
        RegisteredAt = student.RegisteredAt,
        Status = student.Status,
        Role = student.Role,
        PhoneNumber = student.PhoneNumber,
        Grade = student.Grade,
        Profile = student.Profile is null ? null : new StudentProfileDto
        {
            Address = student.Profile.Address,
            City = student.Profile.City,
            Country = student.Profile.Country,
            Bio = student.Profile.Bio,
            LinkedInUrl = student.Profile.LinkedInUrl
        }
    };



    public static void ApplyTo(this CreateStudentDto dto, Student student)
    {
        student.FirstName = dto.FirstName.Trim();
        student.LastName = dto.LastName.Trim();
        student.Email = dto.Email.Trim();
        student.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.PassWordHash.Trim());
        student.DateOfBirth = dto.DateOfBirth;
        student.Grade = dto.Grade;
        student.PhoneNumber = dto.PhoneNumber;

        // An omitted profile leaves the existing one unchanged.
        if (dto.Profile is null) return;

        student.Profile ??= new StudentProfile();
        student.Profile.Address = dto.Profile.Address;
        student.Profile.City = dto.Profile.City;
        student.Profile.Country = dto.Profile.Country;
        student.Profile.Bio = dto.Profile.Bio;
        student.Profile.LinkedInUrl = dto.Profile.LinkedInUrl;
    }

    public static void ApplyTo(this UpdateStudentDto dto, Student student)
    {
        student.FirstName = dto.FirstName.Trim();
        student.LastName = dto.LastName.Trim();
        student.Email = dto.Email.Trim();
        student.DateOfBirth = dto.DateOfBirth;
        student.Grade = dto.Grade;
        student.PhoneNumber = dto.PhoneNumber;

        if (dto.Profile is null) return;

        student.Profile ??= new StudentProfile();
        student.Profile.Address = dto.Profile.Address;
        student.Profile.City = dto.Profile.City;
        student.Profile.Country = dto.Profile.Country;
        student.Profile.Bio = dto.Profile.Bio;
        student.Profile.LinkedInUrl = dto.Profile.LinkedInUrl;
    }
}
