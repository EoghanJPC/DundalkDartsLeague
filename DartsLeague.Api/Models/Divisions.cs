using System.ComponentModel.DataAnnotations;

namespace DundalkDartsLeague.Api.Models
{
	public class Divisions
	{
		[Key]
		public int DivisionId { get; set; }

		[MaxLength(50)]
		public string Name { get; set; } = string.Empty;

		public int BestOf { get; set; }
		public int PointsForWin { get; set; }
		public int PointsForDraw { get; set; }
		public int SortOrder { get; set; }

		public List<Team> Teams { get; set; } = new();
	}
}
