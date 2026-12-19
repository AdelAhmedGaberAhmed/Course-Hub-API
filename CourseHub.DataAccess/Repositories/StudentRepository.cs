using CourseHub.DataAccess.Context;
using CourseHub.DataAccess.Entities;
using CourseHub.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CourseHub.DataAccess.Repositories;

public class StudentRepository(
    CourseHubDbContext context,
    ILogger<StudentRepository> logger) : Repository<Student>(context, logger), IStudentRepository
{
    public override async Task<IReadOnlyList<Student>> GetAllAsync(short PageNumber , short PageSize ,CancellationToken cancellationToken = default)
        => await Context.Students
            .AsNoTracking()
            .Skip((PageNumber-1)*PageSize)
            .Take(PageSize)
            .Include(s => s.Profile)
            .OrderBy(s => s.StudentId)
            .ToListAsync(cancellationToken);

    public override Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Context.Students
            .Include(s => s.Profile)
            .FirstOrDefaultAsync(s => s.StudentId == id, cancellationToken);

    public Task<bool> EmailExistsAsync(string email, int? excludingStudentId = null, CancellationToken cancellationToken = default)
        => Context.Students.AnyAsync(s => s.Email == email && s.StudentId != excludingStudentId, cancellationToken);

    public Task<bool> HasEnrollmentsAsync(int studentId, CancellationToken cancellationToken = default)
        => Context.Enrollments.AnyAsync(e => e.StudentId == studentId, cancellationToken);

      

    public Task<Student?> GetByEmailAsync(string email,CancellationToken cancellationToken = default)
    
        => Context.Students
        .FirstOrDefaultAsync(s => s.Email == email, cancellationToken);

    public async Task<IReadOnlyList<Student>?> GetPassedAsync(CancellationToken cancellationToken = default)
     => await Context.Students
              .AsNoTracking()
              .Where(s => s.Grade >=50)
              .OrderBy(s => s.StudentId).ToListAsync(cancellationToken); 


    public async Task<double?> GetAvgAsync(CancellationToken cancellationToken = default)
        => await Context.Students
            .AsNoTracking()
            .Where(s => s.Status == Enums.StudentStatus.Active)
            .AverageAsync(s => s.Grade, cancellationToken);

}