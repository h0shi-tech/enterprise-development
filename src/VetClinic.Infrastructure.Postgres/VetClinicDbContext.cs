using Microsoft.EntityFrameworkCore;
using VetClinic.Domain.Entities;

namespace VetClinic.Infrastructure.Postgres;

/// <summary>
/// Контекст базы данных ветеринарной клиники
/// </summary>
public sealed class VetClinicDbContext(DbContextOptions<VetClinicDbContext> options) : DbContext(options)
{
    public DbSet<Breed> Breeds => Set<Breed>();

    public DbSet<Specialization> Specializations => Set<Specialization>();

    public DbSet<Owner> Owners => Set<Owner>();

    public DbSet<Pet> Pets => Set<Pet>();

    public DbSet<Veterinarian> Veterinarians => Set<Veterinarian>();

    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VetClinicDbContext).Assembly);
        ClinicSeedModel.Apply(modelBuilder);
    }
}
