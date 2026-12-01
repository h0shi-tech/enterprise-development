using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using VetClinic.Contracts.Appointments;
using VetClinic.Contracts.Breeds;
using VetClinic.Contracts.Owners;
using VetClinic.Contracts.Pets;
using VetClinic.Domain.Enums;

namespace VetClinic.Tests;

[Collection("Aspire")]
public class VetClinicApiTests(VetClinicAppFixture fixture)
{
    private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Fact]
    public async Task GetBreeds_ReturnsSeed()
    {
        var breeds = await fixture.Client.GetFromJsonAsync<List<BreedDto>>("/api/breeds", _jsonOptions, Cancel);

        Assert.NotNull(breeds);
        Assert.Equal(14, breeds.Count);
    }

    [Fact]
    public async Task PostBreed_WithoutSpecies_ReturnsBadRequest()
    {
        var response = await fixture.Client.PostAsJsonAsync("/api/breeds", new { name = "Беспородная" }, Cancel);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostBreed_ReturnsCreatedBreed()
    {
        var breedName = $"Мопс-{Guid.NewGuid():N}";
        var response = await fixture.Client.PostAsJsonAsync(
            "/api/breeds",
            new BreedEditDto { Name = breedName, Species = AnimalSpecies.Dog },
            _jsonOptions,
            Cancel);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<BreedDto>(_jsonOptions, Cancel);
        Assert.NotNull(created);
        Assert.Equal(breedName, created.Name);
        Assert.Equal(AnimalSpecies.Dog, created.Species);

        var deleted = await fixture.Client.DeleteAsync($"/api/breeds/{created.Id}", Cancel);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
    }

    [Fact]
    public async Task Analytics_ReturnsCatVeterinariansAndOwners()
    {
        var veterinarians = await fixture.Client.GetFromJsonAsync<List<VeterinarianJson>>(
            "/api/analytics/veterinarians?species=Cat",
            _jsonOptions,
            Cancel);
        var owners = await fixture.Client.GetFromJsonAsync<List<OwnerDto>>(
            "/api/analytics/owners/with-several-pets",
            _jsonOptions,
            Cancel);
        var pets = await fixture.Client.GetFromJsonAsync<List<PetDto>>("/api/veterinarians/3/pets", _jsonOptions, Cancel);

        Assert.NotNull(veterinarians);
        Assert.Equal<int>([1, 2, 6, 11], veterinarians.Select(veterinarian => veterinarian.Id));
        Assert.NotNull(owners);
        Assert.Equal<int>([2, 5, 7, 1], owners.Select(owner => owner.Id));
        Assert.NotNull(pets);
        Assert.Equal<int>([4, 3, 15], pets.Select(pet => pet.Id));
    }

    [Fact]
    public async Task DeleteUsedBreed_ReturnsConflict()
    {
        var response = await fixture.Client.DeleteAsync("/api/breeds/1", Cancel);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task PostAppointment_WithMismatchedSpecies_ReturnsBadRequest()
    {
        var response = await fixture.Client.PostAsJsonAsync(
            "/api/appointments",
            new AppointmentEditDto
            {
                PetId = 1,
                VeterinarianId = 3,
                VisitDateTime = new DateTime(2026, 10, 20, 10, 0, 0),
                RoomNumber = "101"
            },
            _jsonOptions,
            Cancel);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostAppointment_WithUtcTimestamp_ReturnsCreated()
    {
        var response = await fixture.Client.PostAsJsonAsync(
            "/api/appointments",
            new
            {
                petId = 1,
                veterinarianId = 1,
                visitDateTime = "2026-10-20T10:00:00Z",
                roomNumber = "777"
            },
            Cancel);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<AppointmentDto>(_jsonOptions, Cancel);
        Assert.NotNull(created);

        var deleted = await fixture.Client.DeleteAsync($"/api/appointments/{created.Id}", Cancel);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
    }

    [Fact]
    public async Task GetOwnerPets_ReturnsPetsOfOwner()
    {
        var pets = await fixture.Client.GetFromJsonAsync<List<PetDto>>("/api/owners/1/pets", _jsonOptions, Cancel);

        Assert.NotNull(pets);
        Assert.Equal<int>([2, 1], pets.Select(pet => pet.Id));
    }

    private sealed class VeterinarianJson
    {
        public int Id { get; set; }
    }
}
