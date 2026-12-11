

namespace DundalkDartsLeague.Shared.Dtos
{
	public class LeagueTableDto
	{
		public int Position { get; set; }
		public int TeamId { get; set; }
		public string TeamName { get; set; } = string.Empty;
		public int MatchesPlayed { get; set; }
		public int MatchesWon { get; set; }
		public int MatchesDrawn { get; set; }
		public int MatchesLost { get; set; }
		public int GamesWon { get; set; }
		public int GamesLost { get; set; }
		public int LegsWon { get; set; }
		public int LegsLost { get; set; }
		public int Points { get; set; }

		public List<String> Form { get; set; } = new();

		public int GameDifference => GamesWon - GamesLost;
		public int LegDifference => LegsWon - LegsLost;
	}
}
