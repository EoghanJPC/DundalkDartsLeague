using System.ComponentModel.DataAnnotations;

namespace DundalkDartsLeague.Api.Models
{
	public class Competitions
	{
		[Key]
		public int CompetitionId { get; set; }

		[MaxLength(100)]
		public string CompetitionName { get; set; } = string.Empty;

		public Shared.Enums.Competitions Type { get; set; }

		public int SeasonId { get; set; }
		public Season Season { get; set; } = null!;

		public int? DivisionId { get; set; }
		public Divisions? Divisions { get; set; }

		public List<Fixture> Fixtures { get; set; } = new();
	}
}
