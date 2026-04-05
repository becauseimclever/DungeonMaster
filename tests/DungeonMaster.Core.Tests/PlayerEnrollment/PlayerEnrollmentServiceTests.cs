using DungeonMaster.Core.Entities;
using DungeonMaster.Core.Exceptions;
using DungeonMaster.Core.PlayerEnrollment;
using DungeonMaster.Core.Repositories;
using Moq;
using Shouldly;

namespace DungeonMaster.Core.Tests.PlayerEnrollment;

public class PlayerEnrollmentServiceTests
{
    private const int MaxPlayers = 6;
    private readonly Mock<IRepository<Campaign>> _campaignRepository;
    private readonly Mock<IRepository<CampaignPlayer>> _campaignPlayerRepository;
    private readonly IPlayerEnrollmentService _playerEnrollmentService;

    public PlayerEnrollmentServiceTests()
    {
        _campaignRepository = new Mock<IRepository<Campaign>>();
        _campaignPlayerRepository = new Mock<IRepository<CampaignPlayer>>();
        _playerEnrollmentService = new PlayerEnrollmentService(
            _campaignRepository.Object,
            _campaignPlayerRepository.Object);
    }

    [Fact]
    public async Task EnrollPlayerAsync_ValidDiscordUser_AddsCampaignPlayer()
    {
        throw new NotImplementedException("Spec #8 TDD stub.");
    }

    [Fact]
    public async Task EnrollPlayerAsync_AlreadyEnrolled_ThrowsDomainException()
    {
        throw new NotImplementedException("Spec #8 TDD stub.");
    }

    [Fact]
    public async Task EnrollPlayerAsync_CampaignFull_ThrowsDomainException()
    {
        throw new NotImplementedException("Spec #8 TDD stub.");
    }

    [Fact]
    public async Task EnrollPlayerAsync_InactiveCampaign_ThrowsDomainException()
    {
        throw new NotImplementedException("Spec #8 TDD stub.");
    }

    [Fact]
    public async Task RemovePlayerAsync_EnrolledPlayer_SetsIsActiveFalse()
    {
        throw new NotImplementedException("Spec #8 TDD stub.");
    }

    [Fact]
    public async Task RemovePlayerAsync_NotEnrolled_ThrowsDomainException()
    {
        throw new NotImplementedException("Spec #8 TDD stub.");
    }

    [Fact]
    public async Task GetPlayersAsync_ActiveCampaign_ReturnsActivePlayers()
    {
        throw new NotImplementedException("Spec #8 TDD stub.");
    }

    [Fact]
    public async Task GetPlayersAsync_IncludeInactive_ReturnsAll()
    {
        throw new NotImplementedException("Spec #8 TDD stub.");
    }
}
