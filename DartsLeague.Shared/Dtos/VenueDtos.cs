

using System.ComponentModel.DataAnnotations;

namespace DundalkDartsLeague.Shared.Dtos
{
	public class VenueDto
	{
		public int VenueId { get; set; }
		public string VenueName { get; set; }
		public string VenueAddress { get; set; }
	}
	public class VenueSaveDto
	{
		[Required, StringLength(100)]
		public string VenueName { get; set; }

		[StringLength(200)]
		public string VenueAddress { get; set; }
	}
}
