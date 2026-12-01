

using System.ComponentModel.DataAnnotations;
using DundalkDartsLeague.Shared.Enums;

namespace DundalkDartsLeague.Shared.Dtos
{
	public class  CompetitionDto
	{
		public int CompetitionId { get; set; }
		public string CompetitionName { get; set; }
		public Competitions Type { get; set; }
		public int SeasonId { get; set; }
		public string SeasonName { get; set; }
		public int? DivisionId { get; set; }
		public string? DivisionName { get; set; }
	}

	public class CompetitionSaveDto
	{
		[Required, StringLength(100)]
		public string CompetitionName { get; set; } = string.Empty;

		[Required]
		public Competitions Type { get; set; } = Competitions.League;

		public int? DivisionId { get; set; }
	}
}
