using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetClinic.Domain.Entities;

namespace VetClinic.Infrastructure.Postgres.Configurations;

internal sealed class VeterinarianConfiguration : IEntityTypeConfiguration<Veterinarian>
{
    public void Configure(EntityTypeBuilder<Veterinarian> builder)
    {
        builder.ToTable("veterinarians");

        builder.HasKey(veterinarian => veterinarian.Id).HasName("pk_veterinarians");
        builder.Property(veterinarian => veterinarian.Id).HasColumnName("id");
        builder.Property(veterinarian => veterinarian.PassportNumber)
            .HasColumnName("passport_number")
            .HasMaxLength(20)
            .IsRequired();
        builder.Property(veterinarian => veterinarian.FullName).HasColumnName("full_name").HasMaxLength(200).IsRequired();
        builder.Property(veterinarian => veterinarian.SpecializationId).HasColumnName("specialization_id");
        builder.Property(veterinarian => veterinarian.BirthYear).HasColumnName("birth_year");
        builder.Property(veterinarian => veterinarian.ExperienceYears).HasColumnName("experience_years");

        builder.HasOne(veterinarian => veterinarian.Specialization)
            .WithMany()
            .HasForeignKey(veterinarian => veterinarian.SpecializationId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_veterinarians_specializations_specialization_id");

        builder.HasIndex(veterinarian => veterinarian.PassportNumber)
            .IsUnique()
            .HasDatabaseName("ux_veterinarians_passport_number");
        builder.HasIndex(veterinarian => veterinarian.SpecializationId)
            .HasDatabaseName("ix_veterinarians_specialization_id");
        builder.HasIndex(veterinarian => veterinarian.FullName)
            .HasDatabaseName("ix_veterinarians_full_name");
    }
}
