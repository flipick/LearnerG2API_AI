using CLLearnLiteAPI.Helpers;
using CLLearnLiteAPI.Repositories;
using CLLearnLiteAPI.Services;

namespace CLLearnLiteAPI.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRepository(this IServiceCollection services)
    {
        services.AddScoped<ICourseRepository, CourseRepository>();
        services.AddScoped<IAssessmentRepository, AssessmentRepository>();
        services.AddScoped<IGridDataHelperRepository, GridDataHelperRepository>();
        services.AddScoped<ILRSRepository, LRSRepository>();
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<IChatRepository, ChatRepository>();
        services.AddScoped<ILearnerDashboardRepository, LearnerDashboardRepository>();
        return services;
    }

    public static IServiceCollection AddServices(this IServiceCollection services)
    {        
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<RAGBotHelper>();
        return services;
    }

    public static IServiceCollection AddSingletonServices(this IServiceCollection services)
    {
        services.AddSingleton<ILoggerManager, LoggerManager>();
        services.AddSingleton<IJwtAuthManagerRepository, JwtAuthManagerRepository>();
        return services;
    }
}