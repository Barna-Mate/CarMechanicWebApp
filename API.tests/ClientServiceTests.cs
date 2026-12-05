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
    public async Task CreateAsync_AddsClientAndSaves()
    {
        var req = new UpsertClientRequest { Name = "Kiss Anna", Address = "Fő u. 1.", Email = "anna@test.hu" };

        var result = await _service.CreateAsync(req);

        Assert.Equal("Kiss Anna", result.Name);
        _repo.Received(1).Add(Arg.Any<Client>());
        await _repo.Received(1).SaveChangesAsync();
    }

    [Fact]
    public async Task DeleteAsync_MissingClient_ThrowsEntityNotFoundException()
    {
        _repo.GetByIdAsync(99).Returns((Client?)null);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => _service.DeleteAsync(99));
    }
}