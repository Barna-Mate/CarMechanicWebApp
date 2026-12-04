using MechanicAPI.Data.Entities;

namespace MechanicAPI.Repositories;

public interface IClientRepository
{
    Task<List<Client>> GetAllAsync();
    Task<Client?> GetByIdAsync(int id);
    void Add(Client client);
    void Delete(Client client);
    Task SaveChangesAsync();
}