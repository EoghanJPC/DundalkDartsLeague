namespace DundalkDartsLeague.Api.Models
{
	public class Game
	{
		public int GameId { get; set; }

		public int FixtureId { get; set; }
		public Fixture Fixture { get; set; } = null!;

		public int GameNumber { get; set; }

		public int HomePlayerId { get; set; }
		public Player HomePlayer { get; set; } = null!;

		public int AwayPlayerId { get; set; }
		public Player AwayPlayer { get; set; } = null!;

		public int HomeLegsWon { get; set; }
		public int AwayLegsWon { get; set; }
	}
}
