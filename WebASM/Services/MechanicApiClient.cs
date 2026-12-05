using System.Net.Http.Json;
using Mechanic.Shared.Contracts;

namespace WebASM.Services;

public sealed class MechanicApiClient(HttpClient httpClient)
{
    public async Task<List<ClientDto>> GetClientsAsync() =>
        await httpClient.GetFromJsonAsync<List<ClientDto>>("Client") ?? [];

    public async Task CreateClientAsync(UpsertClientRequest request)
    {
        using var response = await httpClient.PostAsJsonAsync("Client", request);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateClientAsync(int id, UpsertClientRequest request)
    {
        using var response = await httpClient.PutAsJsonAsync($"Client/{id}", request);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteClientAsync(int id)
    {
        using var response = await httpClient.DeleteAsync($"Client/{id}");
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<WorkDto>> GetWorksAsync() =>
        await httpClient.GetFromJsonAsync<List<WorkDto>>("Work") ?? [];

    public async Task CreateWorkAsync(CreateWorkRequest request)
    {
        using var response = await httpClient.PostAsJsonAsync("Work", request);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateWorkAsync(int id, UpdateWorkRequest request)
    {
        using var response = await httpClient.PutAsJsonAsync($"Work/{id}", request);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteWorkAsync(int id)
    {
        using var response = await httpClient.DeleteAsync($"Work/{id}");
        response.EnsureSuccessStatusCode();
    }
}