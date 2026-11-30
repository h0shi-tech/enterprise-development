using Microsoft.EntityFrameworkCore;
using VetClinic.Domain.Entities;
using VetClinic.Domain.Enums;
using VetClinic.Domain.Exceptions;
using VetClinic.Domain.Interfaces;

namespace VetClinic.Infrastructure.Postgres.Repositories;

public sealed class BreedRepository(VetClinicDbContext db) : IBreedRepository
{
    public async Task<IReadOnlyList<Breed>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await db.Breeds
            .AsNoTracking()
            .OrderBy(breed => breed.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Breed?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Breeds
            .AsNoTracking()
            .FirstOrDefaultAsync(breed => breed.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Breed>> GetBySpeciesAsync(AnimalSpecies species, CancellationToken cancellationToken = default)
    {
        return await db.Breeds
            .AsNoTracking()
            .Where(breed => breed.Species == species)
            .OrderBy(breed => breed.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Breed> AddAsync(string name, AnimalSpecies species, CancellationToken cancellationToken = default)
    {
        await EnsureNameIsFreeAsync(name, species, null, cancellationToken);

        var breed = new Breed
        {
            Name = name,
            Species = species
        };
        db.Breeds.Add(breed);
        await db.SaveChangesAsync(cancellationToken);
        return breed;
    }

    public async Task<Breed> UpdateAsync(int id, string name, AnimalSpecies species, CancellationToken cancellationToken = default)
    {
        var breed = await db.Breeds.FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new EntityNotFoundException("порода", id);

        await EnsureNameIsFreeAsync(name, species, id, cancellationToken);

        if (breed.Species != species
            && await db.Appointments.AnyAsync(
                appointment => appointment.Pet.BreedId == id
                    && appointment.Veterinarian.Specialization.Species != species,
                cancellationToken))
        {
            throw new DomainRuleException(
                "Нельзя сменить вид породы: у питомцев этой породы есть приёмы у врача другой специализации.");
        }

        breed.Name = name;
        breed.Species = species;
        await db.SaveChangesAsync(cancellationToken);
        return breed;
    }

    public async Task RemoveAsync(int id, CancellationToken cancellationToken = default)
    {
        var breed = await db.Breeds.FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new EntityNotFoundException("порода", id);

        if (await db.Pets.AnyAsync(pet => pet.BreedId == id, cancellationToken))
        {
            throw new EntityInUseException($"Порода «{breed.Name}» указана у питомцев, удаление невозможно.");
        }

        db.Breeds.Remove(breed);
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureNameIsFreeAsync(
        string name,
        AnimalSpecies species,
        int? excludedId,
        CancellationToken cancellationToken)
    {
        var query = db.Breeds.Where(breed => breed.Name == name && breed.Species == species);
        if (excludedId is { } id)
        {
            query = query.Where(breed => breed.Id != id);
        }

        if (await query.AnyAsync(cancellationToken))
        {
            throw new DomainRuleException("Порода с таким названием и видом уже существует.");
        }
    }
}
