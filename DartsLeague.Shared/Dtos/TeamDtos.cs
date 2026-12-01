

using System.ComponentModel.DataAnnotations;

namespace DundalkDartsLeague.Shared.Dtos
{
	public class TeamDto
	{
		public int TeamId { get; set; }
		public string TeamName { get; set; }
		public int DivId { get; set; }
		public string DivName { get; set; }
		public int VenueId { get; set; }
		public string VenueName { get; set; }
	}

	public class TeamSaveDto
	{
		[Required, StringLength(100)]
		public string TeamName { get; set; }

		[Range(1, int.MaxValue)]
		public int DivId { get; set; }

		[Range(1, int.MaxValue)]
		public int VenueId { get; set; }
	}
}
