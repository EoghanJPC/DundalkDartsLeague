using System.ComponentModel.DataAnnotations;

namespace DundalkDartsLeague.Api.Models
{
	public class Venue
	{
		public int VenueId { get; set; }

		[MaxLength(100)]
		public string VenueName { get; set; } = string.Empty;

		[MaxLength(200)]
		public string VenueAddress { get; set; } = string.Empty;

		public List<Team> Teams { get; set; } = new();
	}
}