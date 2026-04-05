using DungeonMaster.Api.Controllers;
using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Exceptions;
using DungeonMaster.Core.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Shouldly;

namespace DungeonMaster.Api.Tests.PlayerEnrollment;

public class PlayerEnrollmentControllerTests
{
    private readonly Mock<IRepository<Campaign>> _campaignRepository;
    private readonly Mock<IRepository<CampaignPlayer>> _campaignPlayerRepository;
    private readonly PlayerEnrollmentController _controller;

    public PlayerEnrollmentControllerTests()
    {
        _campaignRepository = new Mock<IRepository<Campaign>>();
        _campaignPlayerRepository = new Mock<IRepository<CampaignPlayer>>();
        _controller = new PlayerEnrollmentController(
            _campaignRepository.Object,
            _campaignPlayerRepository.Object);
    }

    [Fact]
    public async Task EnrollPlayer_DungeonMasterRole_Returns201()
    {
        throw new NotImplementedException("Spec #8 TDD stub.");
    }

    [Fact]
    public async Task EnrollPlayer_PlayerRole_Returns403()
    {
        throw new NotImplementedException("Spec #8 TDD stub.");
    }

    [Fact]
    public async Task EnrollPlayer_CampaignFull_Returns409()
    {
        throw new NotImplementedException("Spec #8 TDD stub.");
    }

    [Fact]
    public async Task RemovePlayer_DungeonMasterRole_Returns204()
    {
        throw new NotImplementedException("Spec #8 TDD stub.");
    }

    [Fact]
    public async Task GetPlayers_PlayerRole_Returns200WithList()
    {
        throw new NotImplementedException("Spec #8 TDD stub.");
    }
}
