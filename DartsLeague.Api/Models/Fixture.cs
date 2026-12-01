using DundalkDartsLeague.Shared.Enums;

namespace DundalkDartsLeague.Api.Models
{
	public class Fixture
	{
		public class Fixture
		{
			public int FixtureId { get; set; }

			public int CompetitiionId { get; set; }
			public Competitions Competition { get; set; } = null!;

			public int HomeTeamId { get; set; }
			public Team HomeTeam { get; set; } = null!;

			public int AwayTeamId { get; set; }
			public Team AwayTeam { get; set; } = null!;

			public DateTime FixtureDate { get; set; }
			public Fixtures status { get; set; } = Fixtures.Scheduled;

			public int HomeGamesWon { get; set; }
			public int AwayGamesWon { get; set; }

			public int? HomeMotmId { get; set; }
			public Player? HomeMotm { get; set; }

			public int? AwayMotmId { get; set; }
			public Player? AwayMotm { get; set; }

			public DateTime? HomeConfirmed { get; set; }
			public DateTime? AwayConfirmed { get; set; }

			public List<Game> Games { get; set; } = new();
		}
		}
		}
	}
}
