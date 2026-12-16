using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Api.Services;
using DundalkDartsLeague.Shared.Dtos;

namespace DartsLeague.Tests;

public class LeagueTableCalculatorTests
{
	private const int WinPoints = 2;
	private const int DrawPoints = 1;

	private static readonly List<Team> Teams = new()
	{
		new Team { TeamId = 1, TeamName = "Team A" },
		new Team { TeamId = 2, TeamName = "Team B" },
		new Team { TeamId = 3, TeamName = "Team C" },
		new Team { TeamId = 4, TeamName = "Team D" }
	};

	private static Fixture Played(int homeId, int awayId, int homeGames, int awayGames, int daysIn = 0)
	{
		return new Fixture
		{
			HomeTeamId = homeId,
			AwayTeamId = awayId,
			HomeGamesWon = homeGames,
			AwayGamesWon = awayGames,
			FixtureDate = new DateTime(2026, 9, 1).AddDays(daysIn)
		};
	}

	private static List<LeagueTableDto> Table(params Fixture[] fixtures)
	{
		return LeagueTableCalculator.Build(Teams, fixtures, WinPoints, DrawPoints);
	}

	[Fact]
	public void Win_GivesPointsToTheWinnerOnly()
	{
		var table = Table(Played(1, 2, 4, 2));

		var winner = table.Single(r => r.TeamId == 1);
		var loser = table.Single(r => r.TeamId == 2);
		Assert.Equal(WinPoints, winner.Points);
		Assert.Equal(1, winner.MatchesWon);
		Assert.Equal(0, loser.Points);
		Assert.Equal(1, loser.MatchesLost);
	}

	[Fact]
	public void Draw_GivesBothTeamsDrawPoints()
	{
		var table = Table(Played(1, 2, 3, 3));

		var home = table.Single(r => r.TeamId == 1);
		var away = table.Single(r => r.TeamId == 2);
		Assert.Equal(DrawPoints, home.Points);
		Assert.Equal(DrawPoints, away.Points);
		Assert.Equal(1, home.MatchesDrawn);
	}

	[Fact]
	public void LevelOnPoints_GameDifferenceDecides()
	{
		var table = Table(Played(1, 2, 5, 1), Played(3, 4, 4, 2));

		Assert.Equal(1, table[0].TeamId);
		Assert.Equal(3, table[1].TeamId);
		Assert.Equal(1, table[0].Position);
	}

	[Fact]
	public void TeamWithNoMatches_StillShowsInTheTable()
	{
		var table = Table(Played(1, 2, 4, 2));

		Assert.Equal(4, table.Count);
		Assert.Equal(0, table.Single(r => r.TeamId == 4).MatchesPlayed);
	}

	[Fact]
	public void Form_KeepsTheFiveMostRecentResults()
	{
		var fixtures = new List<Fixture>();
		for (int week = 0; week < 5; week++)
		{
			fixtures.Add(Played(1, 2, 4, 2, week * 7)); 
		}
		fixtures.Add(Played(1, 2, 2, 4, 35)); 

		var team = Table(fixtures.ToArray()).Single(r => r.TeamId == 1);

		Assert.Equal(6, team.MatchesPlayed);
		Assert.Equal(5, team.Form.Count);
		Assert.Equal("L", team.Form.Last());
	}
}