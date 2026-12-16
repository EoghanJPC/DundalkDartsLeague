using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Api.Services;
using FixtureStatus = DundalkDartsLeague.Shared.Enums.Fixtures;

namespace DartsLeague.Tests;

public class PlayerStatsCalculatorTests
{
	private static readonly Player Sean = new() { PlayerId = 1, FirstName = "Sean", LastName = "Test", TeamId = 1 };
	private static readonly Player Mark = new() { PlayerId = 11, FirstName = "Mark", LastName = "Test", TeamId = 2 };

	private static Fixture OneGame(int seanLegs, int markLegs)
	{
		var fixture = new Fixture
		{
			HomeTeamId = 1,
			HomeTeam = new Team { TeamId = 1, TeamName = "Team A" },
			AwayTeamId = 2,
			AwayTeam = new Team { TeamId = 2, TeamName = "Team B" },
			status = FixtureStatus.Completed
		};
		fixture.Games.Add(new Game
		{
			GameNumber = 1,
			HomePlayerId = 1,
			HomePlayer = Sean,
			AwayPlayerId = 11,
			AwayPlayer = Mark,
			HomeLegsWon = seanLegs,
			AwayLegsWon = markLegs
		});
		return fixture;
	}

	[Fact]
	public void CountsGamesAndLegs_ForBothPlayers()
	{
		var stats = PlayerStatsCalculator.Build(new List<Fixture> { OneGame(3, 1) });

		var sean = stats.Single(s => s.PlayerId == 1);
		var mark = stats.Single(s => s.PlayerId == 11);
		Assert.Equal(1, sean.GamesWon);
		Assert.Equal(3, sean.LegsWon);
		Assert.Equal(1, sean.LegsLost);
		Assert.Equal(1, mark.GamesLost);
	}

	[Fact]
	public void AddsUpGamesAcrossFixtures()
	{
		var fixtures = new List<Fixture> { OneGame(3, 0), OneGame(3, 2), OneGame(1, 3) };

		var sean = PlayerStatsCalculator.Build(fixtures).Single(s => s.PlayerId == 1);

		Assert.Equal(3, sean.GamesPlayed);
		Assert.Equal(2, sean.GamesWon);
		Assert.Equal(1, sean.GamesLost);
	}
}
