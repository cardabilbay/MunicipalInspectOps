namespace MunicipalInspectOps.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MunicipalInspectOps.Infrastructure.Data;
using MunicipalInspectOps.Infrastructure.Repositories;
using MunicipalInspectOps.Infrastructure.Services;

public static class ServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        string databasePath)
    {
        // Register DbContext
        services.AddDbContext<MunicipalInspectDbContext>(options =>
            options.UseSqlite($"Data Source={databasePath}"));

        // Register Repositories
        services.AddScoped<UserRepository>();
        services.AddScoped<InspectionCaseRepository>();
        services.AddScoped<ViolationRepository>();
        services.AddScoped<InspectorTeamRepository>();
        services.AddScoped<EstablishmentRepository>();
        services.AddScoped<StatusHistoryRepository>();

        // Register Services
        services.AddScoped<AuthenticationService>();
        services.AddScoped<InspectionService>();

        // Register Seeder
        services.AddScoped<DatabaseSeeder>();

        return services;
    }

    public static async Task InitializeDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
        await seeder.SeedAsync();
    }
}
