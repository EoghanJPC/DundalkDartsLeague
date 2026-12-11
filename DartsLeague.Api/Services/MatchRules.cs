namespace DundalkDartsLeague.Api.Services
{
	public enum MatchResult
	{
		HomeWin,
		AwayWin,
		Draw
	}

	public class MatchRules
	{
		public const int GamesToPlay = 6;

		public static int LegsToWin(int bestOf)
		{
			return (bestOf / 2) + 1;
		}

		public static bool IsMatchOver(int homeLegsWon, int awayLegsWon, int bestOf)
		{
			int legsToWin = LegsToWin(bestOf);

			bool homeWon = homeLegsWon == legsToWin && awayLegsWon >= 0 && awayLegsWon < legsToWin;

			bool awayWon = awayLegsWon == legsToWin && homeLegsWon >= 0 && homeLegsWon < legsToWin;

			return homeWon || awayWon;
		}

		public static MatchResult GetMatchResult(int homeLegsWon, int awayLegsWon)
		{
			if (homeLegsWon > awayLegsWon)
			{
				return MatchResult.HomeWin;
			}
			else if (awayLegsWon > homeLegsWon)
			{
				return MatchResult.AwayWin;
			}
			else
			{
				return MatchResult.Draw;
			}
		}
	}
}
