using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Repository;

namespace MigrationService.Services;

public class MigrationService(IServiceProvider serviceProvider, ILogger<MigrationService> logger)
{
    private readonly IServiceProvider _serviceProvider = serviceProvider;
    private readonly ILogger<MigrationService> _logger = logger;

    public async Task MigrateDatabaseAsync()
    {
        try
        {
            _logger.LogInformation("Starting database migration...");

            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<RepositoryDbContext>();

            // Получаем pending миграции
            var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
            var pendingMigrationsList = pendingMigrations.ToList();

            if (!pendingMigrationsList.Any())
            {
                _logger.LogInformation("No pending migrations found.");
                return;
            }

            _logger.LogInformation("Pending migrations: {Migrations}",
                string.Join(", ", pendingMigrationsList));

            // Применяем миграции
            await context.Database.MigrateAsync();

            _logger.LogInformation("Database migration completed successfully. Applied {Count} migrations.",
                pendingMigrationsList.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database migration failed");
            throw;
        }
    }

    public async Task EnsureDatabaseCreatedAsync()
    {
        try
        {
            _logger.LogInformation("Ensuring database is created...");

            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<RepositoryDbContext>();

            await context.Database.EnsureCreatedAsync();

            _logger.LogInformation("Database ensured created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database creation failed");
            throw;
        }
    }

    public async Task<List<string>> GetPendingMigrationsAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RepositoryDbContext>();

        return (await context.Database.GetPendingMigrationsAsync()).ToList();
    }

    public async Task<List<string>> GetAppliedMigrationsAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RepositoryDbContext>();

        return (await context.Database.GetAppliedMigrationsAsync()).ToList();
    }
}
