using System.Linq;
using Azure.Core;
using CourseHub.Business.DTOs;
using CourseHub.Business.Exceptions;
using CourseHub.Business.Mappings;
using CourseHub.Business.Services.Interfaces;
using CourseHub.DataAccess.Entities;
using CourseHub.DataAccess.Repositories.Interfaces;

namespace CourseHub.Business.Services;

public class InstructorService(IInstructorRepository instructors) : IInstructorService
{
    public async Task<IReadOnlyList<InstructorDto>> GetAllAsync(CancellationToken cancellationToken = default)
        => (await instructors.GetAllAsync(cancellationToken)).Select(i => i.ToDto()).ToList();

    public async Task<InstructorDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => (await FindAsync(id, cancellationToken)).ToDto();


    public async Task<InstructorDto?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var instructor = await instructors.GetByEmailAsync(email.Trim(), cancellationToken);
        return instructor?.ToDto();
    }


    public async Task<InstructorDto> CreateAsync(CreateInstructorDto dto, CancellationToken cancellationToken = default)
    {
        await ValidateEmailAsync(dto.Email, null, cancellationToken);
        await ValidateManagerAsync(dto.ManagerId, null, cancellationToken);

        var instructor = new Instructor();
        dto.ApplyTo(instructor); 

        await instructors.AddAsync(instructor, cancellationToken);
        await instructors.SaveChangesAsync(cancellationToken);

        return instructor.ToDto();
    }

    public async Task UpdateAsync(int id, UpdateInstructorDto dto, CancellationToken cancellationToken = default)
    {
        var instructor = await FindAsync(id, cancellationToken);
        await ValidateEmailAsync(dto.Email, id, cancellationToken);
        await ValidateManagerAsync(dto.ManagerId, id, cancellationToken);

        dto.ApplyTo(instructor);
        instructor.IsActive = dto.IsActive!.Value;

        await instructors.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var instructor = await FindAsync(id, cancellationToken);

        if (await instructors.HasCoursesAsync(id, cancellationToken))
            throw new ConflictException("The instructor still has courses. Reassign or delete them first.");

        if (await instructors.HasSubordinatesAsync(id, cancellationToken))
            throw new ConflictException("The instructor manages other instructors. Reassign them first.");

        instructors.Remove(instructor);
        await instructors.SaveChangesAsync(cancellationToken);
    }

    private async Task<Instructor> FindAsync(int id, CancellationToken cancellationToken)
        => await instructors.GetByIdAsync(id, cancellationToken)
           ?? throw new NotFoundException($"Instructor {id} was not found.");

    private async Task ValidateEmailAsync(string email, int? instructorId, CancellationToken cancellationToken)
    {
        if (await instructors.EmailExistsAsync(email.Trim(), instructorId, cancellationToken))
            throw new ConflictException("Another instructor already uses this email.");
    }

    private async Task ValidateManagerAsync(int? managerId, int? instructorId, CancellationToken cancellationToken)
    {
        if (managerId is null) return;

        if (!await instructors.ExistsAsync(managerId.Value, cancellationToken))
            throw new BusinessRuleException($"Manager {managerId} does not exist.");

        // Walk up the management chain so that nobody ends up managing themselves.
        var visited = new HashSet<int>();
        var current = managerId;

        while (current is not null && visited.Add(current.Value))
        {
            if (current == instructorId)
                throw new BusinessRuleException("This manager would create a circular reporting line.");

            current = await instructors.GetManagerIdAsync(current.Value, cancellationToken);
        }
    }
}
