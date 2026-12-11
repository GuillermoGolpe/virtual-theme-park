using DataAccess;
using DataAccess.Repository;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Services;
using Services.Interfaces;

namespace DependencyInjection;

public static class ServiceFactory
{
    public static IServiceCollection AddCustomServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<DbContext, SqlContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                providerOptions => providerOptions.EnableRetryOnFailure()));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAttractionEntryRecordRepository, AttractionEntryRecordRepository>();
        services.AddScoped<IAttractionRepository, AttractionRepository>();
        services.AddScoped<ISystemConfigurationRepository, SystemConfigurationRepository>();
        services.AddScoped<ISpecialEventRepository, SpecialEventRepository>();
        services.AddScoped<IRewardRepository, RewardRepository>();

        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAttractionService, AttractionService>();
        services.AddScoped<IAttractionControlService, AttractionControlService>();
        services.AddScoped<ISpecialEventService, SpecialEventService>();
        services.AddScoped<ISystemConfigurationService, SystemConfigurationService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IScoringService, ScoringService>();
        services.AddScoped<IRewardService, RewardService>();

        services.AddScoped<IScoringStrategy, AttractionTypeScoringStrategy>();
        services.AddScoped<IScoringStrategy, ComboScoringStrategy>();
        services.AddScoped<IScoringStrategy, SpecialEventScoringStrategy>();

        services.AddSingleton<IStrategyPluginLoader>(serviceProvider =>
        {
            var env = serviceProvider.GetRequiredService<IWebHostEnvironment>();
            var backendRoot = Path.GetFullPath(Path.Combine(env.ContentRootPath, "..", ".."));
            var pluginsPath = Path.Combine(backendRoot, "Plugins");

            return new StrategyPluginLoader(pluginsPath);
        });

        return services;
    }
}
