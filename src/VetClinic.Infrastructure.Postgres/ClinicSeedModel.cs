using Microsoft.EntityFrameworkCore;
using VetClinic.Domain.Data;
using VetClinic.Domain.Entities;

namespace VetClinic.Infrastructure.Postgres;

/// <summary>
/// Начальное заполнение базы данных, которое попадает в миграцию
/// </summary>
internal static class ClinicSeedModel
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var seed = new VetClinicSeedData();

        modelBuilder.Entity<Breed>().HasData(seed.Breeds.Select(breed => new
        {
            breed.Id,
            breed.Name,
            Species = breed.Species!.Value
        }));

        modelBuilder.Entity<Specialization>().HasData(seed.Specializations.Select(specialization => new
        {
            specialization.Id,
            specialization.Name,
            Species = specialization.Species!.Value
        }));

        modelBuilder.Entity<Owner>().HasData(seed.Owners.Select(owner => new
        {
            owner.Id,
            owner.FullName,
            owner.PhoneNumber,
            owner.Address
        }));

        modelBuilder.Entity<Pet>().HasData(seed.Pets.Select(pet => new
        {
            pet.Id,
            pet.Name,
            pet.BreedId,
            pet.OwnerId,
            pet.BirthDate,
            pet.Weight
        }));

        modelBuilder.Entity<Veterinarian>().HasData(seed.Veterinarians.Select(veterinarian => new
        {
            veterinarian.Id,
            veterinarian.PassportNumber,
            veterinarian.FullName,
            veterinarian.SpecializationId,
            veterinarian.BirthYear,
            veterinarian.ExperienceYears
        }));

        modelBuilder.Entity<Appointment>().HasData(seed.Appointments.Select(appointment => new
        {
            appointment.Id,
            appointment.PetId,
            appointment.VeterinarianId,
            appointment.VisitDateTime,
            appointment.RoomNumber,
            appointment.IsFollowUp
        }));
    }
}
