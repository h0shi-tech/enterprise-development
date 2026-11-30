using Microsoft.EntityFrameworkCore;
using VetClinic.Domain.Entities;
using VetClinic.Domain.Enums;
using VetClinic.Domain.Exceptions;
using VetClinic.Domain.Interfaces;

namespace VetClinic.Infrastructure.Postgres.Repositories;

public sealed class VeterinarianRepository(VetClinicDbContext db) : IVeterinarianRepository
{
    public async Task<IReadOnlyList<Veterinarian>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await WithSpecialization()
            .AsNoTracking()
            .OrderBy(veterinarian => veterinarian.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Veterinarian?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await WithSpecialization()
            .AsNoTracking()
            .FirstOrDefaultAsync(veterinarian => veterinarian.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Veterinarian>> GetBySpeciesAsync(AnimalSpecies species, CancellationToken cancellationToken = default)
    {
        return await WithSpecialization()
            .AsNoTracking()
            .Where(veterinarian => veterinarian.Specialization.Species == species)
            .OrderBy(veterinarian => veterinarian.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Veterinarian>> GetBySpecializationAsync(int specializationId, CancellationToken cancellationToken = default)
    {
        _ = await db.Specializations.FirstOrDefaultAsync(specialization => specialization.Id == specializationId, cancellationToken)
            ?? throw new EntityNotFoundException("специализация", specializationId);

        return await WithSpecialization()
            .AsNoTracking()
            .Where(veterinarian => veterinarian.SpecializationId == specializationId)
            .OrderBy(veterinarian => veterinarian.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Veterinarian> AddAsync(
        string passportNumber,
        string fullName,
        int specializationId,
        int birthYear,
        int experienceYears,
        CancellationToken cancellationToken = default)
    {
        await EnsurePassportIsFreeAsync(passportNumber, null, cancellationToken);

        var specialization = await db.Specializations.FirstOrDefaultAsync(item => item.Id == specializationId, cancellationToken)
            ?? throw new EntityNotFoundException("специализация", specializationId);

        var veterinarian = new Veterinarian
        {
            PassportNumber = passportNumber,
            FullName = fullName,
            SpecializationId = specialization.Id,
            Specialization = specialization,
            BirthYear = birthYear,
            ExperienceYears = experienceYears
        };
        db.Veterinarians.Add(veterinarian);
        await db.SaveChangesAsync(cancellationToken);
        return veterinarian;
    }

    public async Task<Veterinarian> UpdateAsync(
        int id,
        string passportNumber,
        string fullName,
        int specializationId,
        int birthYear,
        int experienceYears,
        CancellationToken cancellationToken = default)
    {
        var veterinarian = await db.Veterinarians.FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new EntityNotFoundException("ветеринар", id);

        await EnsurePassportIsFreeAsync(passportNumber, id, cancellationToken);

        var specialization = await db.Specializations.FirstOrDefaultAsync(item => item.Id == specializationId, cancellationToken)
            ?? throw new EntityNotFoundException("специализация", specializationId);

        if (veterinarian.SpecializationId != specializationId
            && await db.Appointments.AnyAsync(
                appointment => appointment.VeterinarianId == id
                    && appointment.Pet.Breed.Species != specialization.Species,
                cancellationToken))
        {
            throw new DomainRuleException(
                "Нельзя сменить специализацию: есть приёмы питомцев другого вида.");
        }

        veterinarian.PassportNumber = passportNumber;
        veterinarian.FullName = fullName;
        veterinarian.SpecializationId = specialization.Id;
        veterinarian.Specialization = specialization;
        veterinarian.BirthYear = birthYear;
        veterinarian.ExperienceYears = experienceYears;
        await db.SaveChangesAsync(cancellationToken);
        return veterinarian;
    }

    public async Task RemoveAsync(int id, CancellationToken cancellationToken = default)
    {
        var veterinarian = await db.Veterinarians.FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new EntityNotFoundException("ветеринар", id);

        if (await db.Appointments.AnyAsync(appointment => appointment.VeterinarianId == id, cancellationToken))
        {
            throw new EntityInUseException(
                $"У врача «{veterinarian.FullName}» есть записи на приём, удаление невозможно.");
        }

        db.Veterinarians.Remove(veterinarian);
        await db.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<Veterinarian> WithSpecialization() =>
        db.Veterinarians.Include(veterinarian => veterinarian.Specialization);

    private async Task EnsurePassportIsFreeAsync(
        string passportNumber,
        int? excludedId,
        CancellationToken cancellationToken)
    {
        var query = db.Veterinarians.Where(veterinarian => veterinarian.PassportNumber == passportNumber);
        if (excludedId is { } id)
        {
            query = query.Where(veterinarian => veterinarian.Id != id);
        }

        if (await query.AnyAsync(cancellationToken))
        {
            throw new DomainRuleException("Врач с таким номером паспорта уже существует.");
        }
    }
}
