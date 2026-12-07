using Mechanic.Shared.Contracts;
using MechanicAPI.Data.Entities;
using MechanicAPI.Exceptions;
using MechanicAPI.Repositories;
using MechanicAPI.Services;
using NSubstitute;
using Xunit;

namespace API.tests;

public class ClientServiceTests
{
    private readonly IClientRepository _repo = Substitute.For<IClientRepository>();
    private readonly ClientService _service;

    public ClientServiceTests() => _service = new ClientService(_repo);

    [Fact]
    public async Task GetAllAsync_ReturnsMappedClientDtos()
    {
        _repo.GetAllAsync().Returns(new List<Client>
        {
            new() { Id = 1, Name = "Kiss Péter", Address = "Debrecen", Email = "peter@test.hu" },
            new() { Id = 2, Name = "Nagy Anna", Address = "Budapest", Email = "anna@test.hu" }
        });

        var result = await _service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Kiss Péter", result[0].Name);
        Assert.Equal("anna@test.hu", result[1].Email);
    }

    [Fact]
    public async Task GetByIdAsync_MissingClient_ReturnsNull()
    {
        _repo.GetByIdAsync(42).Returns((Client?)null);

        var result = await _service.GetByIdAsync(42);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_TrimsFields_AddsClientAndSaves()
    {
        var req = new UpsertClientRequest
        {
            Name = "  Kiss Anna  ",
            Address = "  Fő u. 1.  ",
            Email = "  anna@test.hu  "
        };

        var result = await _service.CreateAsync(req);

        Assert.Equal("Kiss Anna", result.Name);
        Assert.Equal("Fő u. 1.", result.Address);
        Assert.Equal("anna@test.hu", result.Email);
        _repo.Received(1).Add(Arg.Any<Client>());
        await _repo.Received(1).SaveChangesAsync();
    }

    [Fact]
    public async Task UpdateAsync_ExistingClient_UpdatesFieldsAndSaves()
    {
        var existing = new Client { Id = 1, Name = "Régi", Address = "Régi cím", Email = "regi@test.hu" };
        _repo.GetByIdAsync(1).Returns(existing);

        var req = new UpsertClientRequest
        {
            Name = "  Új Név ",
            Address = " Új Cím ",
            Email = " uj@test.hu "
        };

        await _service.UpdateAsync(1, req);

        Assert.Equal("Új Név", existing.Name);
        Assert.Equal("Új Cím", existing.Address);
        Assert.Equal("uj@test.hu", existing.Email);
        await _repo.Received(1).SaveChangesAsync();
    }

    [Fact]
    public async Task DeleteAsync_MissingClient_ThrowsEntityNotFoundException()
    {
        _repo.GetByIdAsync(99).Returns((Client?)null);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => _service.DeleteAsync(99));
        await _repo.DidNotReceive().SaveChangesAsync();
    }
}