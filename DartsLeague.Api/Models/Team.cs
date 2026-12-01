using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;

namespace DundalkDartsLeague.Api.Models
{
	public class Team
	{
		public int TeamId { get; set; }

		[MaxLength(100)]
		public string TeamName { get; set; } = string.Empty;

		public int DivisionId { get; set; }
		public Divisions Division { get; set; } = null!;

		public int VenueId { get; set; }
		public Venue Venue { get; set; } = null!;

		public List<Player> Players { get; set; } = new(); 
	}
}
