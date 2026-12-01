

using System.ComponentModel.DataAnnotations;

namespace DundalkDartsLeague.Shared.Dtos
{
	public class RegisterDto
	{
		[Required, EmailAddress]
		public string Email { get; set; }

		[Required, MinLength(8)]
		public string Password { get; set; }
	}

	public class LoginDto
	{
		[Required, EmailAddress]
		public string Email { get; set; } = string.Empty;

		[Required]
		public string Password { get; set; } = string.Empty;
	}

	public class AuthResponseDto
	{
		public string Token { get; set; } = string.Empty;
		public DateTime ExpiresAt { get; set; }
		public string Email { get; set; } = string.Empty;
		public List<string> Roles { get; set; } = new();
		public int? TeamId { get; set; }
	}

	public class AssignRoleDto
	{
		[Required, EmailAddress]
		public string Email { get; set; } = string.Empty;

		[Required]
		[AllowedValues(Roles.LeagueAdmin, Roles.TeamCaptain, Roles.User)]
		public string Role { get; set; } = string.Empty;

		public int? PlayerId { get; set; }
	}
}

