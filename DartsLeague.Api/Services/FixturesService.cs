using DartsLeague.Api.Repositories;
using DundalkDartsLeague.Api.Mappings;
using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Api.Repositories;
using DundalkDartsLeague.Shared.Dtos;
using DundalkDartsLeague.Shared.Enums;
using Microsoft.Build.Framework;

namespace DundalkDartsLeague.Api.Services
{
	public class FixturesService : IFixturesService
	{
		private readonly IFixtureRepository _fixtures;
		private readonly ICompetitionRepository _competitions;
		private readonly ITeamRepository _teams;
		private readonly IPlayerRespository _players;
		public FixturesService(IFixtureRepository fixtures, ICompetitionRepository competitions, ITeamRepository teams, IPlayerRespository players)
		{
			_fixtures = fixtures;
			_competitions = competitions;
			_teams = teams;
			_players = players;
		}
		
		public async Task<List<FixtureDto>> GetFixturesAsync(int? competitionId)
		{
			var fixtures = competitionId is null
			? await _fixtures.GetAllAsync()
			: await _fixtures.GetByCompetitionAsync(competitionId.Value);
			return fixtures.Select(f => f.FixDTO()).ToList();
		}
		public async Task<List<FixtureDto>> GetUpcomingFixturesAsync(int? divisionId)
		{
			var fixtures = await _fixtures.GetUpcomingAsync(divisionId);
			return fixtures.Select(f => f.FixDTO()).ToList();
		}
		public async Task<Result<FixtureDetailsDto>> GetFixtureByIdAsync(int id)
		{
			var fixture = await _fixtures.GetByIdAsync(id);
			if (fixture is null)
			{
				return NotFound(id);
			}
			return Result<FixtureDetailsDto>.Alright(fixture.FixDetDTO());
		}
		public async Task<Result<FixtureDto>> CreateFixtureAsync(FixtureSaveDto dto)
		{
			var check = await CheckFixtureAsync(dto);
			if (check.Error is not null)
			{
				return Result<FixtureDto>.Invalid(check.Error);
			}
			var fixture = new Fixture();
			dto.CopyFromDto(fixture);
			fixture.Competition = check.Competition!;
			fixture.HomeTeam = check.Home!;
			fixture.AwayTeam = check.Away!;
			await _fixtures.AddAsync(fixture);
			await _fixtures.SaveChangesAsync();
			return Result<FixtureDto>.Alright(fixture.FixDTO());
		}
		public async Task<Result<FixtureDto>> UpdateFixtureAsync(int id, FixtureSaveDto dto)
		{
			var fixture = await _fixtures.GetByIdAsync(id);
			if (fixture is null)
			{
				return Result<FixtureDto>.NotFound(
				$"Fixture {id} was not found.");
			}
			if (fixture.status == Fixtures.Scheduled || fixture.status == Fixtures.Completed)
			{
				return Result<FixtureDto>.Invalid("This fixture already has a result, so it can't be edited.");
			}
			var check = await CheckFixtureAsync(dto);
			if (check.Error is not null)
			{
				return Result<FixtureDto>.Invalid(check.Error);
			}
			dto.CopyFromDto(fixture);
			fixture.Competition = check.Competition!;
			fixture.HomeTeam = check.Home!;
			fixture.AwayTeam = check.Away!;
			_fixtures.Update(fixture);
			await _fixtures.SaveChangesAsync();
			return Result<FixtureDto>.Alright(fixture.FixDTO());
		}
		public async Task<Result<bool>> DeleteFixtureAsync(int id)
		{
			var fixture = await _fixtures.GetByIdAsync(id);
			if (fixture is null)
			{
				return Result<bool>.NotFound(
				$"Fixture {id} was not found.");
			}
			_fixtures.Remove(fixture);
			await _fixtures.SaveChangesAsync();
			return Result<bool>.Alright(true);
		}
		public async Task<Result<FixtureDetailsDto>> SubmitResultsAsync(int id, SubmitResultDto dto, int? callerTeamId, bool isAdmin)
		{
			var fixture = await _fixtures.GetByIdAsync(id);
			if (fixture is null)
			{
				return NotFound(id);
			}
			if (!isAdmin && !IsInFixture(fixture, callerTeamId))
			{
				return Forbidden("Only the two captains in this fixture can enter the result.");
			}
			if (fixture.status == Fixtures.Completed)
			{
				return Invalid("Both captains have already confirmed this result.");
			}

			var numbers = dto.GameResults.Select(g => g.GameNumber).ToList();
			bool numbersOk = numbers.Count >= 1 && numbers.Count <= MatchRules.GamesToPlay
				&& numbers.Distinct().Count() == numbers.Count
				&& numbers.All(n => n >= 1 && n <= MatchRules.GamesToPlay);
			if (!numbersOk)
			{
				return Invalid("Send between 1 and 6 games, numbered 1 to 6, with no repeats.");
			}

			var playerIds = dto.GameResults
			.SelectMany(g => new[] { g.HomePlayerId, g.AwayPlayerId })
			.Distinct()
			.ToList();
			var players = await _players.GetPlayersByIdAsync(playerIds);
			var playersById = players.ToDictionary(p => p.PlayerId);
			foreach (var game in dto.GameResults)
			{
				if (!playersById.TryGetValue(game.HomePlayerId, out var home) ||
				home.TeamId != fixture.HomeTeamId)
				{
					return Invalid($"Game {game.GameNumber}: the home player " + $"isn't on {fixture.HomeTeam.TeamName}.");
				}
				if (!playersById.TryGetValue(game.AwayPlayerId, out var away) || away.TeamId != fixture.AwayTeamId)
				{
					return Invalid($"Game {game.GameNumber}: the away player " + $"isn't on {fixture.AwayTeam.TeamName}.");
				}
			}
			bool homeRepeated = dto.GameResults.Select(g => g.HomePlayerId)
			.Distinct().Count() != dto.GameResults.Count;
			bool awayRepeated = dto.GameResults.Select(g => g.AwayPlayerId)
			.Distinct().Count() != dto.GameResults.Count;
			if (homeRepeated || awayRepeated)
			{
				return Invalid("A player can only play one game per night.");
			}
			int bestOf = fixture.Competition.Divisions?.BestOf?? 5;
			foreach (var game in dto.GameResults)
			{
				if (!MatchRules.IsMatchOver(game.HomeLegs, game.AwayLegs,
				bestOf))
				{
					return Invalid($"Game {game.GameNumber}: " + $"{game.HomeLegs}-{game.AwayLegs} isn't a finished " + $"best-of-{bestOf} game.");
				}
			}
			fixture.Games.Clear();
			foreach (var game in dto.GameResults.OrderBy(g => g.GameNumber))
			{
				fixture.Games.Add(new Game
				{
					GameNumber = game.GameNumber,
					HomePlayer = playersById[game.HomePlayerId],
					AwayPlayer = playersById[game.AwayPlayerId],
					HomeLegsWon = game.HomeLegs,
					AwayLegsWon = game.AwayLegs
				});
			}
			fixture.HomeGamesWon = dto.GameResults.Count(g => g.HomeLegs > g.AwayLegs);
			fixture.AwayGamesWon = dto.GameResults.Count(g => g.AwayLegs > g.HomeLegs);
			bool allGamesIn = dto.GameResults.Count == MatchRules.GamesToPlay;
			fixture.status = allGamesIn ? Fixtures.ToBeConfirmed : Fixtures.Scheduled;
			fixture.HomeConfirmed = null;
			fixture.AwayConfirmed = null;
			if (allGamesIn)
			{
				SignForCaller(fixture, callerTeamId);
			}
			await _fixtures.SaveChangesAsync();
			return Result<FixtureDetailsDto>.Alright(fixture.FixDetDTO());
		}
		public async Task<Result<FixtureDetailsDto>> ConfirmResultAsync(int id, int? callerTeamId, bool isAdmin)
		{
			var fixture = await _fixtures.GetByIdAsync(id);
			if (fixture is null)
			{
				return NotFound(id);
			}
			if (fixture.status != Fixtures.ToBeConfirmed)
			{
				return Invalid("There is no result waiting to be confirmed.");
			}
			if (isAdmin)
			{
				fixture.HomeConfirmed ??= DateTime.UtcNow;
				fixture.AwayConfirmed ??= DateTime.UtcNow;
			}
			else if (IsInFixture(fixture, callerTeamId))
			{
				bool alreadySigned = callerTeamId == fixture.HomeTeamId ? fixture.HomeConfirmed is not null : fixture.AwayConfirmed is not null;

				if (alreadySigned)
				{
					return Invalid("You've already signed this result. The other captain needs to confirm it.");
				}
				SignForCaller(fixture, callerTeamId);
			}
			else
			{
				return Forbidden("Only the captains in this fixture can confirm.");
			}
			if (fixture.HomeConfirmed is not null &&
			fixture.AwayConfirmed is not null)
			{
				fixture.status = Fixtures.Completed;
			}
			await _fixtures.SaveChangesAsync();
			return Result<FixtureDetailsDto>.Alright(fixture.FixDetDTO());
		}
		public async Task<Result<FixtureDetailsDto>> SetManOfTheMatchAsync(int fixtureId, MotmDto motm, int? TeamId, bool isAdmin)
		{
			var fixture = await _fixtures.GetByIdAsync(fixtureId);
			if (fixture is null)
			{
				return NotFound(fixtureId);
			}
			if (fixture.Games.Count == 0)
			{
				return Invalid("Enter the result before picking man of the match.");
			}
			var game = fixture.Games.FirstOrDefault(g =>
			g.HomePlayerId == motm.PlayerId || g.AwayPlayerId == motm.PlayerId);
			if (game is null)
			{
				return Invalid("That player didn't play in this fixture.");
			}
			bool playedForHome = game.HomePlayerId == motm.PlayerId;
			if (!isAdmin)
			{
				if (!IsInFixture(fixture, TeamId))
				{
					return Forbidden("Only the captains in this fixture can pick man of the match.");
				}
				bool callerIsHome = TeamId == fixture.HomeTeamId;
				if (callerIsHome == playedForHome)
				{
					return Invalid("Pick a player from the other team.");
				}
			}
			if (playedForHome)
			{
				fixture.HomeMotm = game.HomePlayer;
			}
			else
			{
				fixture.AwayMotm = game.AwayPlayer;
			}
			await _fixtures.SaveChangesAsync();
			return Result<FixtureDetailsDto>.Alright(fixture.FixDetDTO());
		}
	
		private static bool IsInFixture(Fixture fixture, int? teamId)
		{
			return teamId == fixture.HomeTeamId || teamId == fixture.AwayTeamId;
		}
		private static void SignForCaller(Fixture fixture, int? callerTeamId)
		{
			if (callerTeamId == fixture.HomeTeamId)
			{
				fixture.HomeConfirmed = DateTime.UtcNow;
			}
			else if (callerTeamId == fixture.AwayTeamId)
			{
				fixture.AwayConfirmed = DateTime.UtcNow;
			}
		}
		private static Result<FixtureDetailsDto> NotFound(int id) => Result<FixtureDetailsDto>.NotFound($"Fixture {id} was not found.");
		private static Result<FixtureDetailsDto> Invalid(string error) => Result<FixtureDetailsDto>.Invalid(error);
		private static Result<FixtureDetailsDto> Forbidden(string error) => Result<FixtureDetailsDto>.Forbidden(error);
		private async Task<FixtureCheck> CheckFixtureAsync(FixtureSaveDto dto)
		{
			if (dto.HomeTeamId == dto.AwayTeamId)
			{
				return FixtureCheck.Fail("A team can't play against itself.");
			}
			if (dto.Status != Fixtures.Scheduled &&
			dto.Status != Fixtures.Postponed)
			{
				return FixtureCheck.Fail(
				"Use the result and confirm endpoints to finish a fixture.");
			}
			var competition = await _competitions.GetByIdAsync(dto.CompetitionId);
			var home = await _teams.GetByIdAsync(dto.HomeTeamId);
			var away = await _teams.GetByIdAsync(dto.AwayTeamId);
			if (competition is null || home is null || away is null)
			{
				return FixtureCheck.Fail("That competition or team doesn't exist.");
			}
			if (competition.DivisionId is not null &&
			(home.DivisionId != competition.DivisionId ||
			away.DivisionId != competition.DivisionId))
			{
				return FixtureCheck.Fail("Both teams must be in this competition's division.");
			}
			return new FixtureCheck(null, competition, home, away);
		}
		private record FixtureCheck(string? Error, Models.Competitions? Competition,
		Team? Home, Team? Away)
		{
			public static FixtureCheck Fail(string error) =>
			new(error, null, null, null);
		}
	}
}