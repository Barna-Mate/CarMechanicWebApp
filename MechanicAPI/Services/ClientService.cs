using Mechanic.Shared.Contracts;
using MechanicAPI.Data.Entities;
using MechanicAPI.Exceptions;
using MechanicAPI.Repositories;

namespace MechanicAPI.Services;

public class ClientService(IClientRepository repository) : IClientService
{
    public async Task<List<ClientDto>> GetAllAsync()
    {
        var clients = await repository.GetAllAsync();
        return clients.Select(ToDto).ToList();
    }

    public async Task<ClientDto?> GetByIdAsync(int id)
    {
        var client = await repository.GetByIdAsync(id);
        return client is null ? null : ToDto(client);
    }

    public async Task<ClientDto> CreateAsync(UpsertClientRequest request)
    {
        var client = new Client
        {
            Name = request.Name.Trim(),
            Address = request.Address.Trim(),
            Email = request.Email.Trim()
        };

        repository.Add(client);
        await repository.SaveChangesAsync();
        return ToDto(client);
    }

    public async Task UpdateAsync(int id, UpsertClientRequest request)
    {
        var existing = await repository.GetByIdAsync(id)
            ?? throw new EntityNotFoundException($"Ügyfél nem található (ID: {id}).");

        existing.Name = request.Name.Trim();
        existing.Address = request.Address.Trim();
        existing.Email = request.Email.Trim();

        await repository.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await repository.GetByIdAsync(id)
            ?? throw new EntityNotFoundException($"Ügyfél nem található (ID: {id}).");

        repository.Delete(existing);
        await repository.SaveChangesAsync();
    }

    private static ClientDto ToDto(Client c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Address = c.Address,
        Email = c.Email
    };
}