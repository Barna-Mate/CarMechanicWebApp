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

    public WorkServiceTests()
    {
        _workRepo.GetActiveWorksAsync().Returns(new List<Work>());
        _service = new WorkService(_workRepo, _clientRepo);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedWorkDtosWithClientName()
    {
        _workRepo.GetAllAsync().Returns(new List<Work>
        {
            new()
            {
                Id = 1,
                ClientId = 5,
                Client = new Client { Id = 5, Name = "Kiss Péter" },
                LicensePlate = "ABC-123",
                ProductionDate = 2018,
                WorkCategory = WorkCategories.Motor,
                ShortDescription = "Olajcsere",
                Severity = 4,
                Progress = ProgressValues.FelvettMunka,
                EstimatedHours = 3.2
            }
        });

        var result = await _service.GetAllAsync();

        var item = Assert.Single(result);
        Assert.Equal("Kiss Péter", item.ClientName);
        Assert.Equal("ABC-123", item.LicensePlate);
        Assert.Equal(3.2, item.EstimatedHours);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_CreatesWithFelvettMunkaAndNormalizesPlate()
    {
        var client = new Client { Id = 1, Name = "Nagy Anna" };
        _clientRepo.GetByIdAsync(1).Returns(client);

        var req = new CreateWorkRequest
        {
            ClientId = 1,
            LicensePlate = " abc-123 ",
            ProductionDate = 2019,
            WorkCategory = WorkCategories.Fekberendezes,
            ShortDescription = "  Fékbetét csere  ",
            Severity = 6
        };

        var result = await _service.CreateAsync(req);

        Assert.Equal("ABC-123", result.LicensePlate);
        Assert.Equal("Fékbetét csere", result.ShortDescription);
        Assert.Equal(ProgressValues.FelvettMunka, result.Progress);
        _workRepo.Received(1).Add(Arg.Any<Work>());
        await _workRepo.Received(2).SaveChangesAsync();
    }

    [Fact]
    public async Task CreateAsync_MissingClient_ThrowsEntityNotFoundException()
    {
        _clientRepo.GetByIdAsync(99).Returns((Client?)null);
        var req = new CreateWorkRequest { ClientId = 99, LicensePlate = "ABC-123", ShortDescription = "Hiba" };

        await Assert.ThrowsAsync<EntityNotFoundException>(() => _service.CreateAsync(req));
        _workRepo.DidNotReceive().Add(Arg.Any<Work>());
    }

    [Fact]
    public async Task UpdateAsync_ValidForwardTransition_UpdatesFieldsAndSaves()
    {
        var client = new Client { Id = 1, Name = "Kiss Péter" };
        var existing = new Work { Id = 1, ClientId = 1, Progress = ProgressValues.FelvettMunka };
        _workRepo.GetByIdAsync(1).Returns(existing);
        _clientRepo.GetByIdAsync(1).Returns(client);

        var req = new UpdateWorkRequest
        {
            ClientId = 1,
            LicensePlate = "def-456",
            ProductionDate = 2016,
            WorkCategory = WorkCategories.Futomu,
            ShortDescription = "Futómű beállítás",
            Severity = 5,
            Progress = ProgressValues.ElvegzesAlatt,
            RepairLog = null
        };

        await _service.UpdateAsync(1, req);

        Assert.Equal("DEF-456", existing.LicensePlate);
        Assert.Equal(ProgressValues.ElvegzesAlatt, existing.Progress);
        await _workRepo.Received(2).SaveChangesAsync();
    }

    [Fact]
    public async Task UpdateAsync_ToDoneWithRepairLog_UpdatesSuccessfully()
    {
        var client = new Client { Id = 1, Name = "Kiss Péter" };
        var existing = new Work { Id = 1, ClientId = 1, Progress = ProgressValues.ElvegzesAlatt };
        _workRepo.GetByIdAsync(1).Returns(existing);
        _clientRepo.GetByIdAsync(1).Returns(client);

        var req = new UpdateWorkRequest
        {
            ClientId = 1,
            LicensePlate = "ABC-123",
            ProductionDate = 2018,
            WorkCategory = WorkCategories.Motor,
            ShortDescription = "Olajcsere",
            Severity = 3,
            Progress = ProgressValues.Befejezett,
            RepairLog = "  Olaj és szűrő cserélve.  "
        };

        await _service.UpdateAsync(1, req);

        Assert.Equal(ProgressValues.Befejezett, existing.Progress);
        Assert.Equal("Olaj és szűrő cserélve.", existing.RepairLog);
    }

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
        await _workRepo.DidNotReceive().SaveChangesAsync();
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
        await _workRepo.DidNotReceive().SaveChangesAsync();
    }
}