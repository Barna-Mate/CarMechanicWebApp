using Mechanic.Shared.Contracts;

namespace MechanicAPI.Services;

public interface IWorkService
{
    Task<List<WorkDto>> GetAllAsync();
    Task<WorkDto?> GetByIdAsync(int id);
    Task<WorkDto> CreateAsync(CreateWorkRequest request);
    Task UpdateAsync(int id, UpdateWorkRequest request);
    Task DeleteAsync(int id);
}