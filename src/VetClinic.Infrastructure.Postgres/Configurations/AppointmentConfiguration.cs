using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetClinic.Domain.Entities;

namespace VetClinic.Infrastructure.Postgres.Configurations;

internal sealed class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("appointments");

        builder.HasKey(appointment => appointment.Id).HasName("pk_appointments");
        builder.Property(appointment => appointment.Id).HasColumnName("id");
        builder.Property(appointment => appointment.PetId).HasColumnName("pet_id");
        builder.Property(appointment => appointment.VeterinarianId).HasColumnName("veterinarian_id");
        builder.Property(appointment => appointment.VisitDateTime)
            .HasColumnName("visit_date_time")
            .HasColumnType("timestamp");
        builder.Property(appointment => appointment.RoomNumber).HasColumnName("room_number").HasMaxLength(10).IsRequired();
        builder.Property(appointment => appointment.IsFollowUp).HasColumnName("is_follow_up");

        builder.HasOne(appointment => appointment.Pet)
            .WithMany()
            .HasForeignKey(appointment => appointment.PetId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_appointments_pets_pet_id");

        builder.HasOne(appointment => appointment.Veterinarian)
            .WithMany()
            .HasForeignKey(appointment => appointment.VeterinarianId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_appointments_veterinarians_veterinarian_id");

        builder.HasIndex(appointment => appointment.PetId).HasDatabaseName("ix_appointments_pet_id");
        builder.HasIndex(appointment => appointment.VeterinarianId).HasDatabaseName("ix_appointments_veterinarian_id");
        builder.HasIndex(appointment => new { appointment.RoomNumber, appointment.VisitDateTime })
            .HasDatabaseName("ix_appointments_room_number_visit_date_time");
    }
}
