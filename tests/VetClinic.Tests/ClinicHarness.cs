using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using VetClinic.Application.Services;
using VetClinic.Infrastructure.Postgres;
using VetClinic.Infrastructure.Postgres.Repositories;

namespace VetClinic.Tests;

internal sealed class ClinicHarness : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly VetClinicDbContext _db;

    public ClinicHarness(TimeProvider? time = null)
    {
        var clock = time ?? TimeProvider.System;
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<VetClinicDbContext>()
            .UseSqlite(_connection)
            .Options;
        _db = new VetClinicDbContext(options);
        _db.Database.EnsureCreated();

        Breeds = new BreedService(new BreedRepository(_db), NullLogger<BreedService>.Instance);
        Specializations = new SpecializationService(
            new SpecializationRepository(_db),
            NullLogger<SpecializationService>.Instance);
        Owners = new OwnerService(new OwnerRepository(_db), NullLogger<OwnerService>.Instance);
        Pets = new PetService(new PetRepository(_db), clock, NullLogger<PetService>.Instance);
        Veterinarians = new VeterinarianService(
            new VeterinarianRepository(_db),
            clock,
            NullLogger<VeterinarianService>.Instance);
        Appointments = new AppointmentService(
            new AppointmentRepository(_db),
            new BreedRepository(_db),
            clock,
            NullLogger<AppointmentService>.Instance);
    }

    public BreedService Breeds { get; }

    public SpecializationService Specializations { get; }

    public OwnerService Owners { get; }

    public PetService Pets { get; }

    public VeterinarianService Veterinarians { get; }

    public AppointmentService Appointments { get; }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }
}
