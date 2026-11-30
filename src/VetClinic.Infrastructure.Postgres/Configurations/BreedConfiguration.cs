using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetClinic.Domain.Entities;

namespace VetClinic.Infrastructure.Postgres.Configurations;

internal sealed class BreedConfiguration : IEntityTypeConfiguration<Breed>
{
    public void Configure(EntityTypeBuilder<Breed> builder)
    {
        builder.ToTable("breeds");

        builder.HasKey(breed => breed.Id).HasName("pk_breeds");
        builder.Property(breed => breed.Id).HasColumnName("id");
        builder.Property(breed => breed.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
        builder.Property(breed => breed.Species)
            .HasColumnName("species")
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(breed => new { breed.Name, breed.Species })
            .IsUnique()
            .HasDatabaseName("ux_breeds_name_species");
    }
}
