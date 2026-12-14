using DartsLeague.Api.Repositories;
using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Api.Repositories;
using DundalkDartsLeague.Shared.Dtos;

namespace DundalkDartsLeague.Api.Services
{
	public class LeagueTableService : ILeagueTableService
	{
		private readonly IRepository<Divisions> _divisions;
		private readonly ITeamRepository _teams;
		private readonly IFixtureRepository _fixtures;

		public LeagueTableService(IRepository<Divisions> divisions, ITeamRepository teams, IFixtureRepository fixtures)
		{
			_divisions = divisions;
			_teams = teams;
			_fixtures = fixtures;
		}
		public async Task<Result<List<LeagueTableDto>>> GetLeagueTableAsync(
		int divisionId)
		{
			var division = await _divisions.GetByIdAsync(divisionId);
			if (division is null)
			{
				return Result<List<LeagueTableDto>>.NotFound($"Division {divisionId} was not found.");
			}
			var teams = await _teams.GetByDivisionIdAsync(divisionId);

			var fixtures = await _fixtures.GetCompletedLeagueFixturesAsync(divisionId);
			var table = LeagueTableCalculator.Build(teams, fixtures, division.PointsForWin, division.PointsForDraw);
			return Result<List<LeagueTableDto>>.Alright(table);
		}

		public async Task<Result<List<PlayerStatsDto>>> GetPlayerStatsAsync(int divisionId)
		{
			var division = await _divisions.GetByIdAsync(divisionId);

			if (division is null)
			{
				return Result<List<PlayerStatsDto>>.NotFound($"Division {divisionId} was not found.");
			}

			var fixtures = await _fixtures.GetCompletedLeagueFixturesAsync(divisionId);

			return Result<List<PlayerStatsDto>>.Alright(PlayerStatsCalculator.Build(fixtures));
		}
	}
}