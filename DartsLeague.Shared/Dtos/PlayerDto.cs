

using System.ComponentModel.DataAnnotations;

namespace DundalkDartsLeague.Shared.Dtos
{
	public class PlayerDto
	{
		public int PlayerId { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public int TeamId { get; set; }
		public string TeamName { get; set; }

		public string FullName => $"{FirstName} {LastName}";
	}

	public class PlayerSaveDto
	{
		[Required, StringLength(50)]
		public string FirstName { get; set; } = string.Empty;

		[Required, StringLength(50)]
		public string LastName { get; set; } = String.Empty;

		[Range(1, int.MaxValue)]
		public int TeamId { get; set; }
	}
}
