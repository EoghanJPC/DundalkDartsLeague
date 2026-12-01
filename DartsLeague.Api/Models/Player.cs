using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace DundalkDartsLeague.Api.Models
{
	public class Player
	{
		public int PlayerId { get; set; }

		[MaxLength(50)]
		public string FirstName { get; set; } = string.Empty;

		[MaxLength(50)]
		public string LastName { get; set; } = string.Empty;

		public int TeamId { get; set; }
		public Team Team { get; set; } = null!;

		public string FullName => $"{FirstName} {LastName}";
	}
}
