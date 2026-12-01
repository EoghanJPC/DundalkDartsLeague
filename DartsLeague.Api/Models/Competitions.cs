using System.ComponentModel.DataAnnotations;
using DundalkDartsLeague.Shared.Enums;

namespace DundalkDartsLeague.Api.Models
{
	public class Competitions
	{
		public int CompetitionId { get; set; }

		[MaxLength(100)]
		public string CompetitionName { get; set; } = string.Empty;

		public Competitions type { get; set; }

		public int SeasonId { get; set; }
		public Season Season { get; set; } = null!;

		public int? DivisionId { get; set; }
		public Divisions? Divisions { get; set; }

		public List<Fixture> Fixtures { get; set; } = new();
	}
}
