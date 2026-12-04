using Microsoft.AspNetCore.Identity;

namespace DundalkDartsLeague.Api.Models
{
	public class User : IdentityUser
	{
		public int? PlayerId { get; set; }
		public Player? Player { get; set; }
	}
}
