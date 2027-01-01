
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Application.Interfaces.Services;
using MEHWAR.Application.Services;
using MEHWAR.Core.Interfaces.Repositories;
using MEHWAR.Core.Interfaces.Services;
using MEHWAR.Infrastructure.Repositories;
using MEHWAR.Infrastructure.Services;
using MEHWAR.Application.DTOs.Assistant;
namespace MEHWARX.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        // Cities
        services.AddScoped<ICityRepository, CityRepository>();
        services.AddScoped<ICityService, CityService>();

        // Universities
        services.AddScoped<IUniversityRepository, UniversityRepository>();
        services.AddScoped<IUniversityService, UniversityService>();

        // Service Categories
        services.AddScoped<IServiceCategoryRepository, ServiceCategoryRepository>();
        services.AddScoped<IServiceCategoryService, ServiceCategoryService>();
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        // Housing
        services.AddScoped<IHousingRepository, HousingRepository>();
        services.AddScoped<IHousingService, HousingService>();

        // Services
        services.AddScoped<IServiceRepository, ServiceRepository>();
        services.AddScoped<IServiceListingService, ServiceListingService>();
        services.AddScoped<IHousingDraftService, HousingDraftService>();
        services.AddScoped<IImageStorageService, CloudinaryImageStorageService>();
        services.AddScoped<IHousingDraftRepository, HousingDraftRepository>();
        services.AddScoped<IHousingBrowseRepository, HousingBrowseRepository>();
        services.AddScoped<IHousingBrowseService, HousingBrowseService>();
        // Users
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ISharedHousingRepository, SharedHousingRepository>();
        services.AddScoped<ISharedHousingService, SharedHousingService>();
        services.AddScoped<IHousingSearchRepository, HousingSearchRepository>();
        services.AddScoped<IHousingSearchService, HousingSearchService>();
        // AI Housing Assistant
        services.AddScoped<IAssistantRepository, AssistantRepository>();

        services.AddScoped<IAssistantService, AssistantService>();

        services.AddHttpClient<IGeminiService, GeminiService>(client =>
        {
            client.BaseAddress = new Uri(
                "https://generativelanguage.googleapis.com/"
            );

            client.Timeout = TimeSpan.FromSeconds(30);
        });
                // Owner demand insights
        services.AddMemoryCache();
        services.AddScoped<IDemandRepository, DemandRepository>();
        services.AddScoped<IDemandService, DemandService>();
        services.AddHttpClient<IDemandAdvisor, GeminiDemandAdvisor>(client =>
        {
            client.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
            client.Timeout = TimeSpan.FromSeconds(20);
        });
        return services;
    }
}
