using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetClinic.Domain.Entities;

namespace VetClinic.Infrastructure.Postgres.Configurations;

internal sealed class OwnerConfiguration : IEntityTypeConfiguration<Owner>
{
    public void Configure(EntityTypeBuilder<Owner> builder)
    {
        builder.ToTable("owners");

        builder.HasKey(owner => owner.Id).HasName("pk_owners");
        builder.Property(owner => owner.Id).HasColumnName("id");
        builder.Property(owner => owner.FullName).HasColumnName("full_name").HasMaxLength(200).IsRequired();
        builder.Property(owner => owner.PhoneNumber).HasColumnName("phone_number").HasMaxLength(32).IsRequired();
        builder.Property(owner => owner.Address).HasColumnName("address").HasMaxLength(300);

        builder.HasIndex(owner => owner.FullName).HasDatabaseName("ix_owners_full_name");
    }
}
