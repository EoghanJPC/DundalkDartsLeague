using System.ComponentModel.DataAnnotations;
using DundalkDartsLeague.Shared.Enums;

namespace DundalkDartsLeague.Api.Models
{
	public class Season
	{
		public int SeasonId { get; set; }

		[MaxLength(20)]
		public string SeasonName { get; set; } = string.Empty;

		public bool IsCurrent { get; set; }

		public List<Competitions> Competitions { get; set; } = new();
	}
}
