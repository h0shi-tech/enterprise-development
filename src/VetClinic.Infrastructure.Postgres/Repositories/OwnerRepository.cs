using Microsoft.EntityFrameworkCore;
using VetClinic.Domain.Entities;
using VetClinic.Domain.Exceptions;
using VetClinic.Domain.Interfaces;

namespace VetClinic.Infrastructure.Postgres.Repositories;

public sealed class OwnerRepository(VetClinicDbContext db) : IOwnerRepository
{
    public async Task<IReadOnlyList<Owner>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await db.Owners
            .AsNoTracking()
            .Include(owner => owner.Pets)
            .OrderBy(owner => owner.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Owner?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Owners
            .AsNoTracking()
            .Include(owner => owner.Pets)
            .FirstOrDefaultAsync(owner => owner.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Owner>> GetWithSeveralPetsAsync(CancellationToken cancellationToken = default)
    {
        return await db.Owners
            .AsNoTracking()
            .Include(owner => owner.Pets)
            .Where(owner => owner.Pets.Count > 1)
            .OrderBy(owner => owner.FullName)
            .ToListAsync(cancellationToken);
    }

    public async Task<Owner> AddAsync(string fullName, string phoneNumber, string? address, CancellationToken cancellationToken = default)
    {
        var owner = new Owner
        {
            FullName = fullName,
            PhoneNumber = phoneNumber,
            Address = address
        };
        db.Owners.Add(owner);
        await db.SaveChangesAsync(cancellationToken);
        return owner;
    }

    public async Task<Owner> UpdateAsync(int id, string fullName, string phoneNumber, string? address, CancellationToken cancellationToken = default)
    {
        var owner = await db.Owners
            .Include(item => item.Pets)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new EntityNotFoundException("владелец", id);

        owner.FullName = fullName;
        owner.PhoneNumber = phoneNumber;
        owner.Address = address;
        await db.SaveChangesAsync(cancellationToken);
        return owner;
    }

    public async Task RemoveAsync(int id, CancellationToken cancellationToken = default)
    {
        var owner = await db.Owners
            .Include(item => item.Pets)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new EntityNotFoundException("владелец", id);

        if (owner.Pets.Count > 0)
        {
            throw new EntityInUseException($"У владельца «{owner.FullName}» есть питомцы, удаление невозможно.");
        }

        db.Owners.Remove(owner);
        await db.SaveChangesAsync(cancellationToken);
    }
}
