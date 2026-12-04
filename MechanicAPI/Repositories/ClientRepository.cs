using MechanicAPI.Data;
using MechanicAPI.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace MechanicAPI.Repositories;

public class ClientRepository(MechanicDbContext context) : IClientRepository
{
    public Task<List<Client>> GetAllAsync() =>
        context.Clients.AsNoTracking().OrderBy(c => c.Id).ToListAsync();

    public Task<Client?> GetByIdAsync(int id) =>
        context.Clients.FirstOrDefaultAsync(c => c.Id == id);

    public void Add(Client client) => context.Clients.Add(client);

    public void Delete(Client client) => context.Clients.Remove(client);

    public Task SaveChangesAsync() => context.SaveChangesAsync();
}