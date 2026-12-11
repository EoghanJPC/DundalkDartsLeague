using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Shared.Dtos;

namespace DundalkDartsLeague.Api.Services
{
	public static class LeagueTableCalculator
	{
		public static List<LeagueTableDto> Build(IEnumerable<Team> teams, IEnumerable<Fixture> completedFixtures, int pointsForWin, int pointsForDraw)
		{
			var rows = teams.ToDictionary(t => t.TeamId, t => new LeagueTableDto
			{
				TeamId = t.TeamId,
				TeamName = t.TeamName
			});

			foreach (var fixture in completedFixtures.OrderBy(f => f.FixtureDate))
			{
				if (!rows.TryGetValue(fixture.HomeTeamId, out var home) || !rows.TryGetValue(fixture.AwayTeamId, out var away))
				{
					continue;
				}

				int homeLegs = fixture.Games.Sum(g => g.HomeLegsWon);
				int awayLegs = fixture.Games.Sum(g => g.AwayLegsWon);
				var result = MatchRules.GetMatchResult(fixture.HomeGamesWon,fixture.AwayGamesWon);

				string homeOutcome = result switch
				{
					MatchResult.HomeWin => "W",
					MatchResult.Draw => "D",
					_ => "L"
				};

				string awayOutcome = result switch
				{
					MatchResult.AwayWin => "W",
					MatchResult.Draw => "D",
					_ => "L"
				};

				AddMatch(home, homeOutcome, fixture.HomeGamesWon, fixture.AwayGamesWon, homeLegs, awayLegs, pointsForWin, pointsForDraw);
				
				AddMatch(away, awayOutcome, fixture.AwayGamesWon, fixture.HomeGamesWon, awayLegs, homeLegs, pointsForWin, pointsForDraw);
			}
			
			var table = rows.Values
			.OrderByDescending(r => r.Points)
			.ThenByDescending(r => r.GameDifference)
			.ThenByDescending(r => r.LegDifference)
			.ThenByDescending(r => r.GamesWon)
			.ThenBy(r => r.TeamName)
			.ToList();
				for (int i = 0; i < table.Count; i++)
				{
					table[i].Position = i + 1;
					table[i].Form = table[i].Form.TakeLast(5).ToList();
				}
				return table;
			}

		private static void AddMatch(LeagueTableDto row, string outcome, int gamesFor, int gamesAgainst, int legsFor, int legsAgainst, int pointsForWin, int pointsForDraw)
		{
			row.MatchesPlayed++;
			row.GamesWon += gamesFor;
			row.GamesLost += gamesAgainst;
			row.LegsWon += legsFor;
			row.LegsLost += legsAgainst;
			row.Form.Add(outcome);
			if (outcome == "W")
			{
				row.MatchesWon++;
				row.Points += pointsForWin;
			}
			else if (outcome == "D")
			{
				row.MatchesDrawn++;
				row.Points += pointsForDraw;
			}
			else
			{
				row.MatchesLost++;
			}
		}

	}
}