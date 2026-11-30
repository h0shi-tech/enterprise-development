using Microsoft.EntityFrameworkCore;
using VetClinic.Domain.Entities;
using VetClinic.Domain.Enums;
using VetClinic.Domain.Exceptions;
using VetClinic.Domain.Interfaces;

namespace VetClinic.Infrastructure.Postgres.Repositories;

public sealed class SpecializationRepository(VetClinicDbContext db) : ISpecializationRepository
{
    public async Task<IReadOnlyList<Specialization>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await db.Specializations
            .AsNoTracking()
            .OrderBy(specialization => specialization.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Specialization?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Specializations
            .AsNoTracking()
            .FirstOrDefaultAsync(specialization => specialization.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Specialization>> GetBySpeciesAsync(AnimalSpecies species, CancellationToken cancellationToken = default)
    {
        return await db.Specializations
            .AsNoTracking()
            .Where(specialization => specialization.Species == species)
            .OrderBy(specialization => specialization.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Specialization> AddAsync(string name, AnimalSpecies species, CancellationToken cancellationToken = default)
    {
        await EnsureNameIsFreeAsync(name, species, null, cancellationToken);

        var specialization = new Specialization
        {
            Name = name,
            Species = species
        };
        db.Specializations.Add(specialization);
        await db.SaveChangesAsync(cancellationToken);
        return specialization;
    }

    public async Task<Specialization> UpdateAsync(int id, string name, AnimalSpecies species, CancellationToken cancellationToken = default)
    {
        var specialization = await db.Specializations.FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new EntityNotFoundException("специализация", id);

        await EnsureNameIsFreeAsync(name, species, id, cancellationToken);

        if (specialization.Species != species
            && await db.Appointments.AnyAsync(
                appointment => appointment.Veterinarian.SpecializationId == id
                    && appointment.Pet.Breed.Species != species,
                cancellationToken))
        {
            throw new DomainRuleException(
                "Нельзя сменить вид специализации: у врачей этого профиля есть приёмы животных другого вида.");
        }

        specialization.Name = name;
        specialization.Species = species;
        await db.SaveChangesAsync(cancellationToken);
        return specialization;
    }

    public async Task RemoveAsync(int id, CancellationToken cancellationToken = default)
    {
        var specialization = await db.Specializations.FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new EntityNotFoundException("специализация", id);

        if (await db.Veterinarians.AnyAsync(veterinarian => veterinarian.SpecializationId == id, cancellationToken))
        {
            throw new EntityInUseException(
                $"Специализация «{specialization.Name}» назначена врачам, удаление невозможно.");
        }

        db.Specializations.Remove(specialization);
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureNameIsFreeAsync(
        string name,
        AnimalSpecies species,
        int? excludedId,
        CancellationToken cancellationToken)
    {
        var query = db.Specializations.Where(
            specialization => specialization.Name == name && specialization.Species == species);
        if (excludedId is { } id)
        {
            query = query.Where(specialization => specialization.Id != id);
        }

        if (await query.AnyAsync(cancellationToken))
        {
            throw new DomainRuleException("Специализация с таким названием и видом уже существует.");
        }
    }
}
