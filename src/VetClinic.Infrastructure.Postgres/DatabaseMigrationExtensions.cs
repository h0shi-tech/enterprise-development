using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace VetClinic.Infrastructure.Postgres;

/// <summary>
/// Применение миграций при старте приложения с ожиданием готовности базы данных
/// </summary>
public static class DatabaseMigrationExtensions
{
    public static async Task MigrateClinicDatabaseAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        const int maxAttempts = 10;

        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<VetClinicDbContext>();
        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("VetClinic.Infrastructure.Postgres.Migrations");

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await db.Database.MigrateAsync(cancellationToken);
                logger.LogInformation("Миграции базы данных применены");
                return;
            }
            catch (Exception exception) when (attempt < maxAttempts && exception is not OperationCanceledException)
            {
                logger.LogWarning(
                    exception,
                    "Не удалось применить миграции, попытка {Attempt} из {MaxAttempts}",
                    attempt,
                    maxAttempts);
                await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
            }
        }
    }
}
