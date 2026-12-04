

using System.ComponentModel.DataAnnotations;
using DundalkDartsLeague.Shared.Enums;

namespace DundalkDartsLeague.Shared.Dtos
{
	public class FixtureDto
	{
		public int FixtureId { get; set; }
		public int CompetitionId { get; set; }
		public string CompetitionName { get; set; }
		public DateTime MatchDay { get; set; }
		public int HomeTeamId { get; set; }
		public string HomeTeamName { get; set; }
		public int AwayTeamId { get; set; }
		public string AwayTeamName { get; set; }
		public string VenueName { get; set; }
		public Fixtures status { get; set; }
		public int HomeScore { get; set; }
		public int AwayScore { get; set; }
	}

	public class FixtureDetailsDto : FixtureDto
	{
		public string? HomePlayerMotm { get; set; }
		public string? AwayPlayerMotm { get; set; }
		public bool HomeCaptainSigned { get; set; }
		public bool AwayCaptainSigned { get; set; }
		public List<GameDto> Games { get; set; } = new();
	}

	public class FixtureSaveDto
	{
		[Range(1, int.MaxValue)]
		public int CompetitionId { get; set; }

		[Range(1, int.MaxValue)]
		public int HomeTeamId { get; set; }

		[Range(1, int.MaxValue)]
		public int AwayTeamId { get; set; }

		public DateTime MatchDay { get; set; }

		public Fixtures Status { get; set; } = Fixtures.Scheduled;
	}
}
