using DartsLeague.Api.Repositories;
using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Api.Repositories;
using DundalkDartsLeague.Api.Services;
using DundalkDartsLeague.Shared.Dtos;
using Moq;
using FixtureStatus = DundalkDartsLeague.Shared.Enums.Fixtures;

namespace DartsLeague.Tests;
public class FixturesServiceTests
{
	private readonly Mock<IFixtureRepository> _fixtureRepo = new();
	private readonly Mock<IPlayerRespository> _playerRepo = new();
	private readonly List<Player> _players = new();
	private readonly Fixture _fixture;
	private readonly FixturesService _service;

	public FixturesServiceTests()
	{
		var home = new Team { TeamId = 1, TeamName = "Team A" };
		var away = new Team { TeamId = 2, TeamName = "Team B" };

		for (int n = 1; n <= 6; n++)
		{
			_players.Add(new Player { PlayerId = n, FirstName = "Home", LastName = $"Player {n}", TeamId = 1, Team = home });
			_players.Add(new Player { PlayerId = 10 + n, FirstName = "Away", LastName = $"Player {n}", TeamId = 2, Team = away });
		}

		_fixture = new Fixture
		{
			FixtureId = 1,
			HomeTeamId = 1,
			HomeTeam = home,
			AwayTeamId = 2,
			AwayTeam = away,
			Competition = new Competitions
			{
				CompetitionName = "Premier League",
				Divisions = new Divisions { BestOf = 5 }
			}
		};

		_fixtureRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(_fixture);
		_playerRepo.Setup(r => r.GetPlayersByIdAsync(It.IsAny<List<int>>())).ReturnsAsync(_players);

		_service = new FixturesService(_fixtureRepo.Object, Mock.Of<ICompetitionRepository>(),
			Mock.Of<ITeamRepository>(), _playerRepo.Object);
	}

	private static SubmitResultDto MakeResult(int games, int homeWins)
	{
		var dto = new SubmitResultDto();
		for (int n = 1; n <= games; n++)
		{
			bool homeWon = n <= homeWins;
			dto.GameResults.Add(new GameResultDto
			{
				GameNumber = n,
				HomePlayerId = n,
				AwayPlayerId = 10 + n,
				HomeLegs = homeWon ? 3 : 1,
				AwayLegs = homeWon ? 1 : 3
			});
		}
		return dto;
	}

	[Fact]
	public async Task AllSixGames_WaitsForTheOtherCaptain()
	{
		var result = await _service.SubmitResultsAsync(1, MakeResult(6, 4), 1, false);

		Assert.Equal(Status.Alright, result.Status);
		Assert.Equal(FixtureStatus.ToBeConfirmed, _fixture.status);
		Assert.Equal(4, _fixture.HomeGamesWon);
		Assert.Equal(2, _fixture.AwayGamesWon);
		Assert.NotNull(_fixture.HomeConfirmed);
		Assert.Null(_fixture.AwayConfirmed);
	}

	[Fact]
	public async Task SomeGames_KeepsTheFixtureLive()
	{
		var result = await _service.SubmitResultsAsync(1, MakeResult(3, 2), 1, false);

		Assert.Equal(Status.Alright, result.Status);
		Assert.Equal(FixtureStatus.Scheduled, _fixture.status);
		Assert.Equal(2, _fixture.HomeGamesWon);
		Assert.Null(_fixture.HomeConfirmed);
	}

	[Fact]
	public async Task TeamNotInFixture_CannotEnterResult()
	{
		var result = await _service.SubmitResultsAsync(1, MakeResult(6, 4), 99, false);

		Assert.Equal(Status.Forbidden, result.Status);
		_fixtureRepo.Verify(r => r.SaveChangesAsync(), Times.Never());
	}

	[Fact]
	public async Task UnfinishedGame_IsRejected()
	{
		var dto = MakeResult(6, 4);
		dto.GameResults[0].HomeLegs = 2;
		dto.GameResults[0].AwayLegs = 2;

		var result = await _service.SubmitResultsAsync(1, dto, 1, false);

		Assert.Equal(Status.Invalid, result.Status);
	}

	[Fact]
	public async Task PlayerCannotPlayTwiceInOneNight()
	{
		var dto = MakeResult(6, 4);
		dto.GameResults[1].HomePlayerId = 1;

		var result = await _service.SubmitResultsAsync(1, dto, 1, false);

		Assert.Equal(Status.Invalid, result.Status);
	}

	[Fact]
	public async Task PlayerFromTheOtherTeam_IsRejected()
	{
		var dto = MakeResult(6, 4);
		dto.GameResults[0].HomePlayerId = 11; 

		var result = await _service.SubmitResultsAsync(1, dto, 1, false);

		Assert.Equal(Status.Invalid, result.Status);
	}

	[Fact]
	public async Task BothCaptainsSign_CompletesTheFixture()
	{
		await _service.SubmitResultsAsync(1, MakeResult(6, 4), 1, false);

		var result = await _service.ConfirmResultAsync(1, 2, false); 

		Assert.Equal(Status.Alright, result.Status);
		Assert.Equal(FixtureStatus.Completed, _fixture.status);
	}

	[Fact]
	public async Task Confirm_BeforeAllGamesAreIn_IsRejected()
	{
		await _service.SubmitResultsAsync(1, MakeResult(3, 2), 1, false);

		var result = await _service.ConfirmResultAsync(1, 2, false);

		Assert.Equal(Status.Invalid, result.Status);
		Assert.Equal(FixtureStatus.Scheduled, _fixture.status);
	}

	[Fact]
	public async Task SameCaptainCannotSignTwice()
	{
		await _service.SubmitResultsAsync(1, MakeResult(6, 4), 1, false);

		var result = await _service.ConfirmResultAsync(1, 1, false);

		Assert.Equal(Status.Invalid, result.Status);
		Assert.Equal(FixtureStatus.ToBeConfirmed, _fixture.status);
	}

	[Fact]
	public async Task UnknownFixture_IsNotFound()
	{
		var result = await _service.ConfirmResultAsync(42, 1, false);

		Assert.Equal(Status.NotFound, result.Status);
	}

	[Fact]
	public async Task ManOfTheMatch_MustComeFromTheOtherTeam()
	{
		_fixture.Games.Add(new Game
		{
			GameNumber = 1,
			HomePlayerId = 1,
			HomePlayer = _players.Single(p => p.PlayerId == 1),
			AwayPlayerId = 11,
			AwayPlayer = _players.Single(p => p.PlayerId == 11),
			HomeLegsWon = 3,
			AwayLegsWon = 1
		});

		var ownPlayer = await _service.SetManOfTheMatchAsync(1, new MotmDto { PlayerId = 1 }, 1, false);
		var otherPlayer = await _service.SetManOfTheMatchAsync(1, new MotmDto { PlayerId = 11 }, 1, false);

		Assert.Equal(Status.Invalid, ownPlayer.Status);
		Assert.Equal(Status.Alright, otherPlayer.Status);
		Assert.Equal(11, _fixture.AwayMotm!.PlayerId);
	}
}
