using Mechanic.Shared.Enums;
using MechanicAPI.Data;
using MechanicAPI.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace MechanicAPI.Repositories;

public class WorkRepository(MechanicDbContext context) : IWorkRepository
{
    public Task<List<Work>> GetAllAsync() =>
        context.Works.AsNoTracking().Include(w => w.Client).OrderBy(w => w.Id).ToListAsync();

    public Task<Work?> GetByIdAsync(int id) =>
        context.Works.Include(w => w.Client).FirstOrDefaultAsync(w => w.Id == id);

    public Task<List<Work>> GetActiveWorksAsync() =>
        context.Works.Where(w => w.Progress != ProgressValues.Befejezett).ToListAsync();

    public void Add(Work work) => context.Works.Add(work);

    public void Delete(Work work) => context.Works.Remove(work);

    public Task SaveChangesAsync() => context.SaveChangesAsync();
}