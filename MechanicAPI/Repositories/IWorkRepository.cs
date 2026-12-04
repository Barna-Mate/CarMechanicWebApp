using MechanicAPI.Data.Entities;

namespace MechanicAPI.Repositories;

public interface IWorkRepository
{
    Task<List<Work>> GetAllAsync();
    Task<Work?> GetByIdAsync(int id);
    Task<List<Work>> GetActiveWorksAsync();
    void Add(Work work);
    void Delete(Work work);
    Task SaveChangesAsync();
}