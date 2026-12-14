using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using VetClinic.Contracts.Appointments;
using VetClinic.Contracts.Breeds;
using VetClinic.Contracts.Owners;
using VetClinic.Contracts.Pets;
using VetClinic.Contracts.Specializations;
using VetClinic.Contracts.Veterinarians;

namespace VetClinic.Client.Services;

/// <summary>
/// Клиент REST API ветеринарной клиники.
/// </summary>
public sealed class ClinicApiClient(HttpClient httpClient)
{
    private static readonly JsonSerializerOptions _jsonOptions = CreateJsonOptions();

    public Task<IReadOnlyList<BreedDto>> GetBreedsAsync(CancellationToken cancellationToken = default)
        => GetListAsync<BreedDto>("api/breeds", cancellationToken);

    public Task<IReadOnlyList<SpecializationDto>> GetSpecializationsAsync(CancellationToken cancellationToken = default)
        => GetListAsync<SpecializationDto>("api/specializations", cancellationToken);

    public Task<IReadOnlyList<OwnerDto>> GetOwnersAsync(CancellationToken cancellationToken = default)
        => GetListAsync<OwnerDto>("api/owners", cancellationToken);

    public Task<IReadOnlyList<PetDto>> GetPetsAsync(CancellationToken cancellationToken = default)
        => GetListAsync<PetDto>("api/pets", cancellationToken);

    public Task<IReadOnlyList<VeterinarianDto>> GetVeterinariansAsync(CancellationToken cancellationToken = default)
        => GetListAsync<VeterinarianDto>("api/veterinarians", cancellationToken);

    public Task<IReadOnlyList<AppointmentDto>> GetAppointmentsAsync(CancellationToken cancellationToken = default)
        => GetListAsync<AppointmentDto>("api/appointments", cancellationToken);

    public Task<IReadOnlyList<OwnerDto>> GetOwnersWithSeveralPetsAsync(CancellationToken cancellationToken = default)
        => GetListAsync<OwnerDto>("api/analytics/owners/with-several-pets", cancellationToken);

    public Task<IReadOnlyList<AppointmentDto>> GetCurrentMonthAppointmentsAsync(
        string roomNumber,
        CancellationToken cancellationToken = default)
        => GetListAsync<AppointmentDto>(
            $"api/analytics/appointments?roomNumber={Uri.EscapeDataString(roomNumber)}",
            cancellationToken);

    public async Task CreateAppointmentAsync(
        AppointmentEditDto appointment,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync("api/appointments", appointment, _jsonOptions, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task UpdateAppointmentAsync(
        int id,
        AppointmentEditDto appointment,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync(
            $"api/appointments/{id}",
            appointment,
            _jsonOptions,
            cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task DeleteAppointmentAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.DeleteAsync($"api/appointments/{id}", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    private async Task<IReadOnlyList<T>> GetListAsync<T>(
        string path,
        CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(path, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<List<T>>(_jsonOptions, cancellationToken)
            ?? [];
    }

    private static async Task EnsureSuccessAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var message = $"API вернул ошибку HTTP {(int)response.StatusCode}.";

        if (response.Content.Headers.ContentType?.MediaType is "application/problem+json" or "application/json")
        {
            try
            {
                var problem = await response.Content.ReadFromJsonAsync<ApiProblem>(_jsonOptions, cancellationToken);
                var errors = problem?.Errors?.Values.SelectMany(messages => messages).ToArray();
                message = errors is { Length: > 0 }
                    ? string.Join(" ", errors)
                    : problem?.Detail ?? problem?.Title ?? message;
            }
            catch (JsonException)
            {
            }
        }

        throw new HttpRequestException(message, null, response.StatusCode);
    }

    private static JsonSerializerOptions CreateJsonOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }

    private sealed record ApiProblem(
        string? Title,
        string? Detail,
        Dictionary<string, string[]>? Errors);
}
