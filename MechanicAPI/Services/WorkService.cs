using Mechanic.Shared.Contracts;
using Mechanic.Shared.Enums;
using MechanicAPI.Data.Entities;
using MechanicAPI.Exceptions;
using MechanicAPI.Repositories;

namespace MechanicAPI.Services;

public class WorkService(IWorkRepository workRepository, IClientRepository clientRepository) : IWorkService
{
    public async Task<List<WorkDto>> GetAllAsync()
    {
        var works = await workRepository.GetAllAsync();
        return works.Select(ToDto).ToList();
    }

    public async Task<WorkDto?> GetByIdAsync(int id)
    {
        var work = await workRepository.GetByIdAsync(id);
        return work is null ? null : ToDto(work);
    }

    public async Task<WorkDto> CreateAsync(CreateWorkRequest request)
    {
        var client = await clientRepository.GetByIdAsync(request.ClientId)
            ?? throw new EntityNotFoundException($"Ügyfél nem található (ID: {request.ClientId}).");

        var work = new Work
        {
            ClientId = client.Id,
            Client = client,
            LicensePlate = request.LicensePlate.Trim().ToUpperInvariant(),
            ProductionDate = request.ProductionDate,
            WorkCategory = request.WorkCategory,
            ShortDescription = request.ShortDescription.Trim(),
            Severity = request.Severity,
            Progress = ProgressValues.FelvettMunka
        };

        workRepository.Add(work);
        await workRepository.SaveChangesAsync();
        await RecalculateActiveEstimatesAsync();

        return ToDto(work);
    }

    public async Task UpdateAsync(int id, UpdateWorkRequest request)
    {
        var work = await workRepository.GetByIdAsync(id)
            ?? throw new EntityNotFoundException($"Munka nem található (ID: {id}).");

        if ((int)request.Progress < (int)work.Progress)
        {
            throw new ValidationRuleException("A munka állapota csak előre léptethető.");
        }

        if (request.Progress == ProgressValues.Befejezett && string.IsNullOrWhiteSpace(request.RepairLog))
        {
            throw new ValidationRuleException("Befejezett állapothoz a javítási napló kitöltése kötelező.");
        }

        var client = await clientRepository.GetByIdAsync(request.ClientId)
            ?? throw new EntityNotFoundException($"Ügyfél nem található (ID: {request.ClientId}).");

        work.ClientId = client.Id;
        work.Client = client;
        work.LicensePlate = request.LicensePlate.Trim().ToUpperInvariant();
        work.ProductionDate = request.ProductionDate;
        work.WorkCategory = request.WorkCategory;
        work.ShortDescription = request.ShortDescription.Trim();
        work.Severity = request.Severity;
        work.Progress = request.Progress;
        work.RepairLog = string.IsNullOrWhiteSpace(request.RepairLog) ? null : request.RepairLog.Trim();

        await workRepository.SaveChangesAsync();
        await RecalculateActiveEstimatesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var work = await workRepository.GetByIdAsync(id)
            ?? throw new EntityNotFoundException($"Munka nem található (ID: {id}).");

        workRepository.Delete(work);
        await workRepository.SaveChangesAsync();
        await RecalculateActiveEstimatesAsync();
    }

    private async Task RecalculateActiveEstimatesAsync()
    {
        var activeWorks = await workRepository.GetActiveWorksAsync();
        int activeCount = activeWorks.Count;

        foreach (var item in activeWorks)
        {
            item.EstimatedHours = WorkHourCalculator.Calculate(
                item.WorkCategory,
                item.ProductionDate,
                item.Severity,
                activeCount);
        }

        await workRepository.SaveChangesAsync();
    }

    private static WorkDto ToDto(Work w) => new()
    {
        Id = w.Id,
        ClientId = w.ClientId,
        ClientName = w.Client?.Name ?? string.Empty,
        LicensePlate = w.LicensePlate,
        ProductionDate = w.ProductionDate,
        WorkCategory = w.WorkCategory,
        ShortDescription = w.ShortDescription,
        Severity = w.Severity,
        RepairLog = w.RepairLog,
        Progress = w.Progress,
        EstimatedHours = w.EstimatedHours
    };
}