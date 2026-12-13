using System.ComponentModel.DataAnnotations;
using VetClinic.Contracts.Appointments;

namespace VetClinic.Client.Models;

/// <summary>
/// Модель формы создания приёма: свойства изменяемые, в отличие от DTO.
/// </summary>
public sealed class AppointmentFormModel
{
    [Required(ErrorMessage = "Выберите питомца.")]
    public int? PetId { get; set; }

    [Required(ErrorMessage = "Выберите врача.")]
    public int? VeterinarianId { get; set; }

    [Required(ErrorMessage = "Укажите дату и время приёма.")]
    public DateTime? VisitDateTime { get; set; }

    [Required(ErrorMessage = "Укажите номер кабинета.")]
    [StringLength(10, MinimumLength = 1, ErrorMessage = "Номер кабинета должен содержать от 1 до 10 символов.")]
    public string RoomNumber { get; set; } = "101";

    public bool IsFollowUp { get; set; }

    public AppointmentEditDto ToDto() => new()
    {
        PetId = PetId,
        VeterinarianId = VeterinarianId,
        VisitDateTime = VisitDateTime,
        RoomNumber = RoomNumber.Trim(),
        IsFollowUp = IsFollowUp
    };
}
