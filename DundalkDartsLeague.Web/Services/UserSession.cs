
	using DundalkDartsLeague.Shared.Dtos;

	namespace DundalkDartsLeague.Web.Services
	{
		public class UserSession
		{
			public AuthResponseDto? Login { get; private set; }
			public bool IsLoggedIn => Login is not null && Login.ExpiresAt > DateTime.UtcNow;
			public string? Token => Login?.Token;

			public void SignIn(AuthResponseDto login) => Login = login;
			public void SignOut() => Login = null;
		}
	}
}
