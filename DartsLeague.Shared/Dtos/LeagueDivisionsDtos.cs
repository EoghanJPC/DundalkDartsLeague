

using System.ComponentModel.DataAnnotations;

namespace DundalkDartsLeague.Shared.Dtos
{
	public class LeagueDivisionsDto
	{
		public int DivId { get; set; }
		public string DivName { get; set; }
		public int BestOf { get; set; }
		public int WinPoints { get; set; }
		public int DrawPoints { get; set; }
		public int SortOrder { get; set; }
	}

	public class DivisionSaveDto
	{
		public int DivId { get; set; }
		public string DivName { get; set; }

		[AllowedValues(3, 5, 7)]
		public int BestOf { get; set; }

		[Range(0, 10)]
		public int WinPoints { get; set; }

		[Range(0, 10)]
		public int DrawPoints { get; set; }

		[Range(1, 20)]
		public int SortOrder { get; set; }
	}
}

