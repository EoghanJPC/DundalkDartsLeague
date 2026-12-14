
	using DundalkDartsLeague.Shared.Dtos;
using DundalkDartsLeague.Shared;

	namespace DundalkDartsLeague.Web.Services
	{
		public class UserSession
		{
			public AuthResponseDto? Login { get; private set; }
			public bool IsLoggedIn => Login is not null && Login.ExpiresAt > DateTime.UtcNow;
			public string? Token => Login?.Token;
			public bool IsAdmin => IsLoggedIn && Login!.Roles.Contains(Roles.LeagueAdmin);
			public int? TeamId => IsLoggedIn ? Login!.TeamId : null;

		public void SignIn(AuthResponseDto login) => Login = login;
			public void SignOut() => Login = null;
		}
	}
