using VetClinic.Contracts.Appointments;
using VetClinic.Contracts.Breeds;
using VetClinic.Contracts.Owners;
using VetClinic.Contracts.Pets;
using VetClinic.Contracts.Specializations;
using VetClinic.Contracts.Veterinarians;
using VetClinic.Domain.Enums;
using VetClinic.Domain.Exceptions;

namespace VetClinic.Tests;

public class ClinicServiceTests
{
    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Fact]
    public async Task VeterinariansOfCat_MatchLabQuery()
    {
        using var clinic = new ClinicHarness();

        var ids = (await clinic.Veterinarians.GetBySpeciesAsync(AnimalSpecies.Cat, Cancel))
            .Select(veterinarian => veterinarian.Id)
            .ToArray();

        Assert.Equal([1, 2, 6, 11], ids);
    }

    [Fact]
    public async Task PetsOfVeterinarian_AreOrderedByName()
    {
        using var clinic = new ClinicHarness();

        var ids = (await clinic.Pets.GetByVeterinarianAsync(3, Cancel)).Select(pet => pet.Id).ToArray();

        Assert.Equal([4, 3, 15], ids);
    }

    [Fact]
    public async Task FollowUpsOfBreed_MatchLabQuery()
    {
        using var clinic = new ClinicHarness();

        Assert.Equal(3, (await clinic.Appointments.CountFollowUpsAsync(1, Cancel)).Count);
        Assert.Equal(0, (await clinic.Appointments.CountFollowUpsAsync(7, Cancel)).Count);
    }

    [Fact]
    public async Task OwnersWithSeveralPets_AreOrderedByFullName()
    {
        using var clinic = new ClinicHarness();

        var ids = (await clinic.Owners.GetWithSeveralPetsAsync(Cancel)).Select(owner => owner.Id).ToArray();

        Assert.Equal([2, 5, 7, 1], ids);
    }

    [Fact]
    public async Task SeptemberAppointmentsInRoom101_MatchLabQuery()
    {
        var clock = new FixedTimeProvider(new DateTimeOffset(2026, 9, 15, 12, 0, 0, TimeSpan.Zero));
        using var clinic = new ClinicHarness(clock);

        var ids = (await clinic.Appointments.GetCurrentMonthAsync("101", Cancel))
            .Select(appointment => appointment.Id)
            .ToArray();

        Assert.Equal([13, 15, 23, 24, 28], ids);
    }

    [Fact]
    public async Task NewBreed_DoesNotReuseDeletedIdentifier()
    {
        using var clinic = new ClinicHarness();
        var created = await clinic.Breeds.CreateAsync(new BreedEditDto { Name = "Дворняга", Species = AnimalSpecies.Dog }, Cancel);

        await clinic.Breeds.DeleteAsync(created.Id, Cancel);
        var next = await clinic.Breeds.CreateAsync(new BreedEditDto { Name = "Мопс", Species = AnimalSpecies.Dog }, Cancel);

        Assert.NotEqual(created.Id, next.Id);
    }

    [Fact]
    public async Task DeleteUsedBreed_Throws()
    {
        using var clinic = new ClinicHarness();

        var exception = await Assert.ThrowsAsync<EntityInUseException>(() => clinic.Breeds.DeleteAsync(1, Cancel));

        Assert.Contains("Мейн-кун", exception.Message);
    }

    [Fact]
    public async Task CreateAppointment_RejectsSpeciesMismatch()
    {
        using var clinic = new ClinicHarness();

        var exception = await Assert.ThrowsAsync<DomainRuleException>(() => clinic.Appointments.CreateAsync(new AppointmentEditDto
        {
            PetId = 1,
            VeterinarianId = 3,
            VisitDateTime = new DateTime(2026, 10, 20, 10, 0, 0),
            RoomNumber = "101",
            IsFollowUp = false
        }, Cancel));

        Assert.Contains("специализацией", exception.Message);
    }

    [Fact]
    public async Task CreateBreed_WithoutSpecies_Throws()
    {
        using var clinic = new ClinicHarness();

        await Assert.ThrowsAsync<DomainRuleException>(() => clinic.Breeds.CreateAsync(new BreedEditDto
        {
            Name = "Беспородная",
            Species = null
        }, Cancel));
    }

    [Fact]
    public async Task CreateOwner_RejectsInvalidPhone()
    {
        using var clinic = new ClinicHarness();

        await Assert.ThrowsAsync<DomainRuleException>(() => clinic.Owners.CreateAsync(new OwnerEditDto
        {
            FullName = "Тестов Тест Тестович",
            PhoneNumber = "не телефон",
            Address = null
        }, Cancel));
    }

    [Fact]
    public async Task SeedOwnerPhone_PassesValidation()
    {
        using var clinic = new ClinicHarness();
        var owner = await clinic.Owners.GetByIdAsync(1, Cancel);

        var updated = await clinic.Owners.UpdateAsync(owner.Id, new OwnerEditDto
        {
            FullName = owner.FullName,
            PhoneNumber = owner.PhoneNumber,
            Address = owner.Address
        }, Cancel);

        Assert.Equal(owner.PhoneNumber, updated.PhoneNumber);
    }

    [Fact]
    public async Task UpdateBreedSpecies_WithAppointmentsOfAnotherSpecies_Throws()
    {
        using var clinic = new ClinicHarness();

        await Assert.ThrowsAsync<DomainRuleException>(() => clinic.Breeds.UpdateAsync(
            1,
            new BreedEditDto { Name = "Мейн-кун", Species = AnimalSpecies.Dog },
            Cancel));
    }

    [Fact]
    public async Task UpdateSpecializationSpecies_WithAppointmentsOfAnotherSpecies_Throws()
    {
        using var clinic = new ClinicHarness();

        await Assert.ThrowsAsync<DomainRuleException>(() => clinic.Specializations.UpdateAsync(
            1,
            new SpecializationEditDto { Name = "Терапевт", Species = AnimalSpecies.Dog },
            Cancel));
    }

    [Fact]
    public async Task UpdateVeterinarianSpecialization_WithAppointmentsOfAnotherSpecies_Throws()
    {
        using var clinic = new ClinicHarness();
        var veterinarian = await clinic.Veterinarians.GetByIdAsync(1, Cancel);

        await Assert.ThrowsAsync<DomainRuleException>(() => clinic.Veterinarians.UpdateAsync(
            veterinarian.Id,
            new VeterinarianEditDto
            {
                PassportNumber = veterinarian.PassportNumber,
                FullName = veterinarian.FullName,
                SpecializationId = 3,
                BirthYear = veterinarian.BirthYear,
                ExperienceYears = veterinarian.ExperienceYears
            },
            Cancel));
    }

    [Fact]
    public async Task UpdatePetBreed_WithAppointmentsOfAnotherSpecies_Throws()
    {
        using var clinic = new ClinicHarness();
        var pet = await clinic.Pets.GetByIdAsync(1, Cancel);

        await Assert.ThrowsAsync<DomainRuleException>(() => clinic.Pets.UpdateAsync(
            pet.Id,
            new PetEditDto
            {
                Name = pet.Name,
                BreedId = 4,
                OwnerId = pet.OwnerId,
                BirthDate = pet.BirthDate,
                Weight = pet.Weight
            },
            Cancel));
    }

    [Fact]
    public async Task DeleteOwnerWithPets_Throws()
    {
        using var clinic = new ClinicHarness();

        await Assert.ThrowsAsync<EntityInUseException>(() => clinic.Owners.DeleteAsync(1, Cancel));
    }

    [Fact]
    public async Task CreateVeterinarian_WithDuplicatePassport_Throws()
    {
        using var clinic = new ClinicHarness();

        await Assert.ThrowsAsync<DomainRuleException>(() => clinic.Veterinarians.CreateAsync(
            new VeterinarianEditDto
            {
                PassportNumber = "4512 345678",
                FullName = "Новый Врач Иванович",
                SpecializationId = 1,
                BirthYear = 1990,
                ExperienceYears = 5
            },
            Cancel));
    }

    [Fact]
    public async Task CreateAppointment_WithUtcTime_StoresTimeWithoutZone()
    {
        var clock = new FixedTimeProvider(new DateTimeOffset(2026, 9, 15, 12, 0, 0, TimeSpan.Zero));
        using var clinic = new ClinicHarness(clock);

        var created = await clinic.Appointments.CreateAsync(new AppointmentEditDto
        {
            PetId = 1,
            VeterinarianId = 1,
            VisitDateTime = new DateTime(2026, 10, 20, 10, 0, 0, DateTimeKind.Utc),
            RoomNumber = "101"
        }, Cancel);

        Assert.Equal(DateTimeKind.Unspecified, created.VisitDateTime.Kind);
        Assert.Equal(new DateTime(2026, 10, 20, 10, 0, 0), created.VisitDateTime);
    }

    [Fact]
    public async Task CreateSpecialization_WithTooLongName_Throws()
    {
        using var clinic = new ClinicHarness();

        await Assert.ThrowsAsync<DomainRuleException>(() => clinic.Specializations.CreateAsync(
            new SpecializationEditDto
            {
                Name = new string('А', 101),
                Species = AnimalSpecies.Cat
            },
            Cancel));
    }

    [Fact]
    public async Task CreatePet_AppearsInOwnerCollection()
    {
        using var clinic = new ClinicHarness();

        var created = await clinic.Pets.CreateAsync(new PetEditDto
        {
            Name = "Бобик",
            BreedId = 4,
            OwnerId = 8,
            BirthDate = new DateOnly(2024, 1, 10),
            Weight = 12.5
        }, Cancel);

        var pets = await clinic.Pets.GetByOwnerAsync(8, Cancel);
        Assert.Contains(pets, pet => pet.Id == created.Id);
    }
}
