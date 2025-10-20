using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Repository;

try
{
    var host = CreateHostBuilder(args).Build();

    var logger = host.Services.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("Database Migrator started");

    var migrationService = host.Services.GetRequiredService<MigrationService.Services.MigrationService>();

    if (args.Contains("--ensure-created"))
    {
        await migrationService.EnsureDatabaseCreatedAsync();
    }
    else if (args.Contains("--list-pending"))
    {
        var pending = await migrationService.GetPendingMigrationsAsync();
        if (pending.Count != 0)
        {
            logger.LogInformation("Pending migrations:");
            foreach (var migration in pending)
            {
                logger.LogInformation("  - {Migration}", migration);
            }
        }
        else
        {
            logger.LogInformation("No pending migrations");
        }
    }
    else if (args.Contains("--list-applied"))
    {
        var applied = await migrationService.GetAppliedMigrationsAsync();
        if (applied.Count != 0)
        {
            logger.LogInformation("Applied migrations:");
            foreach (var migration in applied)
            {
                logger.LogInformation("  - {Migration}", migration);
            }
        }
        else
        {
            logger.LogInformation("No applied migrations");
        }
    }
    else
    {
        await migrationService.MigrateDatabaseAsync();
    }

    logger.LogInformation("Database migration completed successfully");
}
catch (Exception ex)
{
    Console.WriteLine($"Fatal error: {ex.Message}");
    Environment.Exit(1);
}

static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                services.AddDb();

                services.AddScoped<MigrationService.Services.MigrationService>();
            });
