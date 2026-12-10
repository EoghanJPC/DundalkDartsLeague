using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Api.Repositories;
using DundalkDartsLeague.Shared.Dtos;

namespace DundalkDartsLeague.Api.Services
{
	public class LeagueTableService : ILeagueTableService
	{
		private readonly IRepository<Divisions> _divisions;
		private readonly ITeamRepository _teams;
		public LeagueTableService(IRepository<Divisions> divisions,
		ITeamRepository teams)
		{
			_divisions = divisions;
			_teams = teams;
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
			
			var rows = teams
			.Select((team, index) => new LeagueTableDto
			{
				Position = index + 1,
				TeamId = team.TeamId,
				TeamName = team.TeamName
			})
			.ToList();
			return Result<List<LeagueTableDto>>.Alright(rows);
		}

	}
}