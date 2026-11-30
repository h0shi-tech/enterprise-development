using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetClinic.Domain.Entities;

namespace VetClinic.Infrastructure.Postgres.Configurations;

internal sealed class PetConfiguration : IEntityTypeConfiguration<Pet>
{
    public void Configure(EntityTypeBuilder<Pet> builder)
    {
        builder.ToTable("pets", table => table.HasCheckConstraint("ck_pets_weight_positive", "weight > 0"));

        builder.HasKey(pet => pet.Id).HasName("pk_pets");
        builder.Property(pet => pet.Id).HasColumnName("id");
        builder.Property(pet => pet.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
        builder.Property(pet => pet.BirthDate).HasColumnName("birth_date").HasColumnType("date");
        builder.Property(pet => pet.Weight).HasColumnName("weight");
        builder.Property(pet => pet.BreedId).HasColumnName("breed_id");
        builder.Property(pet => pet.OwnerId).HasColumnName("owner_id");

        builder.Ignore(pet => pet.Species);

        builder.HasOne(pet => pet.Breed)
            .WithMany()
            .HasForeignKey(pet => pet.BreedId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_pets_breeds_breed_id");

        builder.HasOne(pet => pet.Owner)
            .WithMany(owner => owner.Pets)
            .HasForeignKey(pet => pet.OwnerId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_pets_owners_owner_id");

        builder.HasIndex(pet => pet.BreedId).HasDatabaseName("ix_pets_breed_id");
        builder.HasIndex(pet => pet.OwnerId).HasDatabaseName("ix_pets_owner_id");
    }
}
