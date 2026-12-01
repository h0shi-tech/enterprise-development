using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using VetClinic.Domain.Interfaces;
using VetClinic.Infrastructure.Postgres.Repositories;

namespace VetClinic.Infrastructure.Postgres;

public static class DependencyInjection
{
    /// <summary>
    /// Подключение контекста через Aspire-интеграцию Npgsql: строка подключения,
    /// повторные попытки, health-check, логирование и телеметрия.
    /// </summary>
    public static IHostApplicationBuilder AddPostgresClinic(
        this IHostApplicationBuilder builder,
        string connectionName)
    {
        builder.AddNpgsqlDbContext<VetClinicDbContext>(connectionName);
        builder.Services.AddClinicRepositories();
        return builder;
    }

    /// <summary>
    /// Регистрация репозиториев без выбора провайдера.
    /// </summary>
    public static IServiceCollection AddClinicRepositories(this IServiceCollection services)
    {
        services.AddScoped<IBreedRepository, BreedRepository>();
        services.AddScoped<ISpecializationRepository, SpecializationRepository>();
        services.AddScoped<IOwnerRepository, OwnerRepository>();
        services.AddScoped<IPetRepository, PetRepository>();
        services.AddScoped<IVeterinarianRepository, VeterinarianRepository>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();

        return services;
    }
}
