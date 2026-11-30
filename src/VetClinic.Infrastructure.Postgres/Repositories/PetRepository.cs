using Microsoft.EntityFrameworkCore;
using VetClinic.Domain.Entities;
using VetClinic.Domain.Exceptions;
using VetClinic.Domain.Interfaces;

namespace VetClinic.Infrastructure.Postgres.Repositories;

public sealed class PetRepository(VetClinicDbContext db) : IPetRepository
{
    public async Task<IReadOnlyList<Pet>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await WithDetails()
            .AsNoTracking()
            .OrderBy(pet => pet.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Pet?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await WithDetails()
            .AsNoTracking()
            .FirstOrDefaultAsync(pet => pet.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Pet>> GetByOwnerAsync(int ownerId, CancellationToken cancellationToken = default)
    {
        _ = await db.Owners.FirstOrDefaultAsync(owner => owner.Id == ownerId, cancellationToken)
            ?? throw new EntityNotFoundException("владелец", ownerId);

        return await WithDetails()
            .AsNoTracking()
            .Where(pet => pet.OwnerId == ownerId)
            .OrderBy(pet => pet.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Pet>> GetByVeterinarianAsync(int veterinarianId, CancellationToken cancellationToken = default)
    {
        _ = await db.Veterinarians.FirstOrDefaultAsync(veterinarian => veterinarian.Id == veterinarianId, cancellationToken)
            ?? throw new EntityNotFoundException("ветеринар", veterinarianId);

        var petIds = db.Appointments
            .Where(appointment => appointment.VeterinarianId == veterinarianId)
            .Select(appointment => appointment.PetId)
            .Distinct();

        return await WithDetails()
            .AsNoTracking()
            .Where(pet => petIds.Contains(pet.Id))
            .OrderBy(pet => pet.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Pet> AddAsync(string name, int breedId, int ownerId, DateOnly birthDate, double weight, CancellationToken cancellationToken = default)
    {
        var breed = await db.Breeds.FirstOrDefaultAsync(item => item.Id == breedId, cancellationToken)
            ?? throw new EntityNotFoundException("порода", breedId);
        var owner = await db.Owners.FirstOrDefaultAsync(item => item.Id == ownerId, cancellationToken)
            ?? throw new EntityNotFoundException("владелец", ownerId);

        var pet = new Pet
        {
            Name = name,
            BreedId = breed.Id,
            Breed = breed,
            OwnerId = owner.Id,
            Owner = owner,
            BirthDate = birthDate,
            Weight = weight
        };
        db.Pets.Add(pet);
        await db.SaveChangesAsync(cancellationToken);
        return pet;
    }

    public async Task<Pet> UpdateAsync(int id, string name, int breedId, int ownerId, DateOnly birthDate, double weight, CancellationToken cancellationToken = default)
    {
        var pet = await db.Pets.FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new EntityNotFoundException("питомец", id);
        var breed = await db.Breeds.FirstOrDefaultAsync(item => item.Id == breedId, cancellationToken)
            ?? throw new EntityNotFoundException("порода", breedId);
        var owner = await db.Owners.FirstOrDefaultAsync(item => item.Id == ownerId, cancellationToken)
            ?? throw new EntityNotFoundException("владелец", ownerId);

        if (pet.BreedId != breedId
            && await db.Appointments.AnyAsync(
                appointment => appointment.PetId == id
                    && appointment.Veterinarian.Specialization.Species != breed.Species,
                cancellationToken))
        {
            throw new DomainRuleException(
                "Нельзя сменить породу: вид животного не совпадает со специализацией врача на существующих приёмах.");
        }

        pet.Name = name;
        pet.BreedId = breed.Id;
        pet.Breed = breed;
        pet.OwnerId = owner.Id;
        pet.Owner = owner;
        pet.BirthDate = birthDate;
        pet.Weight = weight;
        await db.SaveChangesAsync(cancellationToken);
        return pet;
    }

    public async Task RemoveAsync(int id, CancellationToken cancellationToken = default)
    {
        var pet = await db.Pets.FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new EntityNotFoundException("питомец", id);

        if (await db.Appointments.AnyAsync(appointment => appointment.PetId == id, cancellationToken))
        {
            throw new EntityInUseException($"Питомец «{pet.Name}» записан на приём, удаление невозможно.");
        }

        db.Pets.Remove(pet);
        await db.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<Pet> WithDetails() =>
        db.Pets
            .Include(pet => pet.Breed)
            .Include(pet => pet.Owner);
}
