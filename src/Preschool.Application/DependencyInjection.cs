using Microsoft.Extensions.DependencyInjection;
using Preschool.Application.Services;

namespace Preschool.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IStaffService, StaffService>();
        services.AddScoped<IClassroomService, ClassroomService>();
        services.AddScoped<IAcademicYearService, AcademicYearService>();
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<IGuardianService, GuardianService>();
        services.AddScoped<IDashboardService, DashboardService>();
        return services;
    }
}