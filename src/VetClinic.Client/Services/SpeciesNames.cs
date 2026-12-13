using VetClinic.Domain.Enums;

namespace VetClinic.Client.Services;

public static class SpeciesNames
{
    public static string Label(AnimalSpecies species) => species switch
    {
        AnimalSpecies.Cat => "Кошка",
        AnimalSpecies.Dog => "Собака",
        AnimalSpecies.Rodent => "Грызун",
        AnimalSpecies.Rabbit => "Кролик",
        AnimalSpecies.Bird => "Птица",
        AnimalSpecies.Reptile => "Рептилия",
        AnimalSpecies.Ferret => "Хорёк",
        _ => species.ToString()
    };
}
