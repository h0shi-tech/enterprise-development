using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VetClinic.Domain.Interfaces;
using VetClinic.Infrastructure.Postgres.Repositories;

namespace VetClinic.Infrastructure.Postgres;

public static class DependencyInjection
{
    public static IServiceCollection AddPostgresClinic(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<VetClinicDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql => npgsql.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(3),
                errorCodesToAdd: null)));

        return services.AddClinicRepositories();
    }

    /// <summary>
    /// Регистрация репозиториев и проверки состояния базы данных без выбора провайдера.
    /// Используется тестами, которые подключают SQLite.
    /// </summary>
    public static IServiceCollection AddClinicRepositories(this IServiceCollection services)
    {
        services.AddScoped<IBreedRepository, BreedRepository>();
        services.AddScoped<ISpecializationRepository, SpecializationRepository>();
        services.AddScoped<IOwnerRepository, OwnerRepository>();
        services.AddScoped<IPetRepository, PetRepository>();
        services.AddScoped<IVeterinarianRepository, VeterinarianRepository>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();

        services.AddHealthChecks().AddDbContextCheck<VetClinicDbContext>("postgres");

        return services;
    }
}
