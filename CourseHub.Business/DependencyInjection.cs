using CourseHub.Business.Authentication;
using CourseHub.Business.Services;
using CourseHub.Business.Services.Interfaces;
using CourseHub.DataAccess;

using Microsoft.Extensions.DependencyInjection;

namespace CourseHub.Business;

public static class DependencyInjection
{
    // The API calls only this method; the business layer wires up the data layer itself.
    public static IServiceCollection AddBusiness(this IServiceCollection services, string connectionString)
    {
        services.AddDataAccess(connectionString);

        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<IInstructorService, InstructorService>();
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<IAuthenticationService,AuthenticationService>();


        return services;
    }
}
