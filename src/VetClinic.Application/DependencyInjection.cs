using Microsoft.Extensions.DependencyInjection;
using VetClinic.Application.Services;
using VetClinic.Contracts.Appointments;
using VetClinic.Contracts.Breeds;
using VetClinic.Contracts.Owners;
using VetClinic.Contracts.Pets;
using VetClinic.Contracts.Specializations;
using VetClinic.Contracts.Veterinarians;

namespace VetClinic.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddVetClinicApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IBreedService, BreedService>();
        services.AddScoped<ISpecializationService, SpecializationService>();
        services.AddScoped<IOwnerService, OwnerService>();
        services.AddScoped<IPetService, PetService>();
        services.AddScoped<IVeterinarianService, VeterinarianService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        return services;
    }
}
