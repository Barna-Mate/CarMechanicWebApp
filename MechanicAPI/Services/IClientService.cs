using Mechanic.Shared.Contracts;

namespace MechanicAPI.Services;

public interface IClientService
{
    Task<List<ClientDto>> GetAllAsync();
    Task<ClientDto?> GetByIdAsync(int id);
    Task<ClientDto> CreateAsync(UpsertClientRequest request);
    Task UpdateAsync(int id, UpsertClientRequest request);
    Task DeleteAsync(int id);
}