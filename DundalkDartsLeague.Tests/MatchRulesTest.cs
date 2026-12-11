using DundalkDartsLeague.Api.Services;

namespace DartsLeague.Tests;

public class MatchRulesTests
{
	[Theory]
	[InlineData(5, 3)] 
	[InlineData(3, 2)] 
	public void LegsToWin_IsMoreThanHalfTheLegs(int bestOf, int expected)
	{
		int result = MatchRules.LegsToWin(bestOf);
		Assert.Equal(expected, result);
	}
	[Theory]
	[InlineData(3, 0, 5, true)]
	[InlineData(3, 2, 5, true)]
	[InlineData(1, 3, 5, true)]
	[InlineData(2, 1, 3, true)]
	[InlineData(2, 2, 5, false)] 
	[InlineData(3, 3, 5, false)]
	[InlineData(4, 1, 5, false)] 
	[InlineData(3, 0, 3, false)] 
	public void IsValidGameScore_OnlyAcceptsFinishedGames(int homeLegs, int awayLegs, int bestOf, bool expected)
	{
		bool result = MatchRules.IsMatchOver(homeLegs, awayLegs, bestOf);
		Assert.Equal(expected, result);
	}
	[Theory]
	[InlineData(4, 2, MatchResult.HomeWin)]
	[InlineData(2, 4, MatchResult.AwayWin)]
	[InlineData(3, 3, MatchResult.Draw)]
	public void GetOutcome_HandlesWinsAndDraws(int homeGames, int awayGames, MatchResult expected)
	{
		var result = MatchRules.GetMatchResult(homeGames, awayGames);
		Assert.Equal(expected, result);
	}
}
