namespace MalyshenkoAndreyKt4123.Services;

public static class ServiceExtensions
{
    public static IServiceCollection AddStudentServices(this IServiceCollection services)
    {
        services.AddScoped<ISpecialityService, SpecialityService>();
        services.AddScoped<IGroupService, GroupService>();
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<IDisciplineService, DisciplineService>();
        services.AddScoped<IPerformanceService, PerformanceService>();
        return services;
    }
}
