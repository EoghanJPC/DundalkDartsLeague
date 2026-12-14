
namespace DundalkDartsLeague.Shared.Dtos
{
	public class PlayerStatsDto
	{
		public int PlayerId { get; set; }
		public string PlayerName { get; set; } = string.Empty;
		public int TeamId { get; set; }
		public string TeamName { get; set; } = string.Empty;
		public int GamesPlayed { get; set; }
		public int GamesWon { get; set; }
		public int GamesLost { get; set; }
		public int LegsWon { get; set; }
		public int LegsLost { get; set; }
		public int ManOfTheMatch { get; set; }

		public int WinPercentage => GamesPlayed == 0 ? 0 : (int)Math.Round(100.0 * GamesWon / GamesPlayed);
		public int LegDifference => LegsWon - LegsLost;
	}
}
