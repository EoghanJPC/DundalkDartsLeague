

namespace DundalkDartsLeague.Shared
{
	public static class Roles
	{
		public const string LeagueAdmin = "LeagueAdmin";
		public const string TeamCaptain = "TeamCaptain";
		public const string User = "User";

		public const string AdminCap = LeagueAdmin + "," + TeamCaptain;

		public static readonly string[] AllRoles = new string[] { LeagueAdmin, TeamCaptain, User };
	}
}
