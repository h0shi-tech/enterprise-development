using Microsoft.EntityFrameworkCore;
using VetClinic.Domain.Entities;
using VetClinic.Domain.Exceptions;
using VetClinic.Domain.Interfaces;
using VetClinic.Domain.Rules;

namespace VetClinic.Infrastructure.Postgres.Repositories;

public sealed class AppointmentRepository(VetClinicDbContext db) : IAppointmentRepository
{
    public async Task<IReadOnlyList<Appointment>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await WithDetails()
            .AsNoTracking()
            .OrderBy(appointment => appointment.VisitDateTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<Appointment?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await WithDetails()
            .AsNoTracking()
            .FirstOrDefaultAsync(appointment => appointment.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Appointment>> GetByVeterinarianAsync(int veterinarianId, CancellationToken cancellationToken = default)
    {
        _ = await db.Veterinarians.FirstOrDefaultAsync(veterinarian => veterinarian.Id == veterinarianId, cancellationToken)
            ?? throw new EntityNotFoundException("ветеринар", veterinarianId);

        return await WithDetails()
            .AsNoTracking()
            .Where(appointment => appointment.VeterinarianId == veterinarianId)
            .OrderBy(appointment => appointment.VisitDateTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Appointment>> GetByPetAsync(int petId, CancellationToken cancellationToken = default)
    {
        _ = await db.Pets.FirstOrDefaultAsync(pet => pet.Id == petId, cancellationToken)
            ?? throw new EntityNotFoundException("питомец", petId);

        return await WithDetails()
            .AsNoTracking()
            .Where(appointment => appointment.PetId == petId)
            .OrderBy(appointment => appointment.VisitDateTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Appointment>> GetByRoomAsync(string roomNumber, DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        return await WithDetails()
            .AsNoTracking()
            .Where(appointment => appointment.RoomNumber == roomNumber
                && appointment.VisitDateTime >= from
                && appointment.VisitDateTime < to)
            .OrderBy(appointment => appointment.VisitDateTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountFollowUpsAsync(int breedId, CancellationToken cancellationToken = default)
    {
        _ = await db.Breeds.FirstOrDefaultAsync(breed => breed.Id == breedId, cancellationToken)
            ?? throw new EntityNotFoundException("порода", breedId);

        return await db.Appointments.CountAsync(
            appointment => appointment.IsFollowUp && appointment.Pet.BreedId == breedId,
            cancellationToken);
    }

    public async Task<Appointment> AddAsync(
        int petId,
        int veterinarianId,
        DateTime visitDateTime,
        string roomNumber,
        bool isFollowUp,
        CancellationToken cancellationToken = default)
    {
        var pet = await db.Pets
            .Include(item => item.Breed)
            .FirstOrDefaultAsync(item => item.Id == petId, cancellationToken)
            ?? throw new EntityNotFoundException("питомец", petId);
        var veterinarian = await db.Veterinarians
            .Include(item => item.Specialization)
            .FirstOrDefaultAsync(item => item.Id == veterinarianId, cancellationToken)
            ?? throw new EntityNotFoundException("ветеринар", veterinarianId);

        SpeciesMatch.Ensure(pet, veterinarian);

        var appointment = new Appointment
        {
            PetId = pet.Id,
            Pet = pet,
            VeterinarianId = veterinarian.Id,
            Veterinarian = veterinarian,
            VisitDateTime = visitDateTime,
            RoomNumber = roomNumber,
            IsFollowUp = isFollowUp
        };
        db.Appointments.Add(appointment);
        await db.SaveChangesAsync(cancellationToken);
        return appointment;
    }

    public async Task<Appointment> UpdateAsync(
        int id,
        int petId,
        int veterinarianId,
        DateTime visitDateTime,
        string roomNumber,
        bool isFollowUp,
        CancellationToken cancellationToken = default)
    {
        var appointment = await db.Appointments.FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new EntityNotFoundException("запись на приём", id);
        var pet = await db.Pets
            .Include(item => item.Breed)
            .FirstOrDefaultAsync(item => item.Id == petId, cancellationToken)
            ?? throw new EntityNotFoundException("питомец", petId);
        var veterinarian = await db.Veterinarians
            .Include(item => item.Specialization)
            .FirstOrDefaultAsync(item => item.Id == veterinarianId, cancellationToken)
            ?? throw new EntityNotFoundException("ветеринар", veterinarianId);

        SpeciesMatch.Ensure(pet, veterinarian);

        appointment.PetId = pet.Id;
        appointment.Pet = pet;
        appointment.VeterinarianId = veterinarian.Id;
        appointment.Veterinarian = veterinarian;
        appointment.VisitDateTime = visitDateTime;
        appointment.RoomNumber = roomNumber;
        appointment.IsFollowUp = isFollowUp;
        await db.SaveChangesAsync(cancellationToken);
        return appointment;
    }

    public async Task RemoveAsync(int id, CancellationToken cancellationToken = default)
    {
        var appointment = await db.Appointments.FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new EntityNotFoundException("запись на приём", id);

        db.Appointments.Remove(appointment);
        await db.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<Appointment> WithDetails() =>
        db.Appointments
            .Include(appointment => appointment.Pet)
            .ThenInclude(pet => pet.Breed)
            .Include(appointment => appointment.Pet)
            .ThenInclude(pet => pet.Owner)
            .Include(appointment => appointment.Veterinarian)
            .ThenInclude(veterinarian => veterinarian.Specialization);
}
