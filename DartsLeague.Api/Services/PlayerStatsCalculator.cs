using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Shared.Dtos;

namespace DundalkDartsLeague.Api.Services
{
	public static class PlayerStatsCalculator
	{
		public static List<PlayerStatsDto> Build(IEnumerable<Fixture> completedFixtures)
		{
			var stats = new Dictionary<int, PlayerStatsDto>();

			foreach (var fixture in completedFixtures)
			{
				foreach (var game in fixture.Games)
				{
					AddGame(stats, game.HomePlayer, fixture.HomeTeam.TeamName, game.HomeLegsWon, game.AwayLegsWon);
					AddGame(stats, game.AwayPlayer, fixture.AwayTeam.TeamName, game.AwayLegsWon, game.HomeLegsWon);
				}

				AddManOfTheMatch(stats, fixture.HomeMotmId);
				AddManOfTheMatch(stats, fixture.AwayMotmId);
			}

			return stats.Values
				.OrderByDescending(s => s.GamesWon)
				.ThenByDescending(s => s.WinPercentage)
				.ThenByDescending(s => s.LegDifference)
				.ThenBy(s => s.PlayerName)
				.ToList();
		}

		private static void AddGame(Dictionary<int, PlayerStatsDto> stats, Player player,
			string teamName, int legsFor, int legsAgainst)
		{
			if (!stats.TryGetValue(player.PlayerId, out var line))
			{
				line = new PlayerStatsDto
				{
					PlayerId = player.PlayerId,
					PlayerName = player.FullName,
					TeamId = player.TeamId,
					TeamName = teamName
				};

				stats[player.PlayerId] = line;
			}

			line.GamesPlayed++;
			line.LegsWon += legsFor;
			line.LegsLost += legsAgainst;

			if (legsFor > legsAgainst)
			{
				line.GamesWon++;
			}
			else
			{
				line.GamesLost++;
			}
		}

		private static void AddManOfTheMatch(Dictionary<int, PlayerStatsDto> stats, int? playerId)
		{
			if (playerId != null && stats.TryGetValue(playerId.Value, out var line))
			{
				line.ManOfTheMatch++;
			}
		}
	}
}
