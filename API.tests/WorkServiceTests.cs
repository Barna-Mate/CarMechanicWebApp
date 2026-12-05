using Mechanic.Shared.Contracts;
using Mechanic.Shared.Enums;
using MechanicAPI.Data.Entities;
using MechanicAPI.Exceptions;
using MechanicAPI.Repositories;
using MechanicAPI.Services;
using NSubstitute;
using Xunit;

namespace API.tests;

public class WorkServiceTests
{
    private readonly IWorkRepository _workRepo = Substitute.For<IWorkRepository>();
    private readonly IClientRepository _clientRepo = Substitute.For<IClientRepository>();
    private readonly WorkService _service;

    public WorkServiceTests() => _service = new WorkService(_workRepo, _clientRepo);

    [Fact]
    public async Task UpdateAsync_BackwardProgress_ThrowsValidationRuleException()
    {
        var existing = new Work { Id = 1, ClientId = 1, Progress = ProgressValues.ElvegzesAlatt };
        _workRepo.GetByIdAsync(1).Returns(existing);

        var req = new UpdateWorkRequest
        {
            ClientId = 1,
            LicensePlate = "ABC-123",
            ProductionDate = 2015,
            ShortDescription = "Olajcsere",
            Severity = 3,
            Progress = ProgressValues.FelvettMunka
        };

        await Assert.ThrowsAsync<ValidationRuleException>(() => _service.UpdateAsync(1, req));
    }

    [Fact]
    public async Task UpdateAsync_DoneWithoutRepairLog_ThrowsValidationRuleException()
    {
        var existing = new Work { Id = 1, ClientId = 1, Progress = ProgressValues.ElvegzesAlatt };
        _workRepo.GetByIdAsync(1).Returns(existing);

        var req = new UpdateWorkRequest
        {
            ClientId = 1,
            LicensePlate = "ABC-123",
            ProductionDate = 2015,
            ShortDescription = "Olajcsere",
            Severity = 3,
            Progress = ProgressValues.Befejezett,
            RepairLog = "   "
        };

        await Assert.ThrowsAsync<ValidationRuleException>(() => _service.UpdateAsync(1, req));
    }
}