using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetClinic.Domain.Entities;

namespace VetClinic.Infrastructure.Postgres.Configurations;

internal sealed class SpecializationConfiguration : IEntityTypeConfiguration<Specialization>
{
    public void Configure(EntityTypeBuilder<Specialization> builder)
    {
        builder.ToTable("specializations");

        builder.HasKey(specialization => specialization.Id).HasName("pk_specializations");
        builder.Property(specialization => specialization.Id).HasColumnName("id");
        builder.Property(specialization => specialization.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
        builder.Property(specialization => specialization.Species)
            .HasColumnName("species")
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(specialization => new { specialization.Name, specialization.Species })
            .IsUnique()
            .HasDatabaseName("ux_specializations_name_species");
    }
}
