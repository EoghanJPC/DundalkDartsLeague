using DundalkDartsLeague.Api.Mappings;
using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Api.Repositories;
using DundalkDartsLeague.Shared.Dtos;

namespace DundalkDartsLeague.Api.Services
{
	public class TeamService : ITeamService
	{
		private readonly ITeamRepository _teams;
		private readonly IRepository<Divisions> _divisions;
		private readonly IRepository<Venue> _venues;
		public TeamService(ITeamRepository teams, IRepository<Divisions> divisions, IRepository<Venue> venues)
		{
			_teams = teams;
			_divisions = divisions;
			_venues = venues;
		}
		public async Task<List<TeamDto>> GetTeamsAsync(int? divisionId)
		{
			var teams = divisionId is null
			? await _teams.GetAllAsync()
			: await _teams.GetByDivisionIdAsync(divisionId.Value);
			return teams.Select(t => t.TeamDTO()).ToList();
		}
		public async Task<Result<TeamDto>> GetTeamByIdAsync(int id)
		{
			var team = await _teams.GetByIdAsync(id);
			if (team is null)
			{
				return Result<TeamDto>.NotFound($"Team {id} was not found.");
			}
			return Result<TeamDto>.Alright(team.TeamDTO());
		}
		public async Task<Result<TeamDto>> CreateTeamAsync(TeamSaveDto dto)
		{
			var division = await _divisions.GetByIdAsync(dto.DivId);
			var venue = await _venues.GetByIdAsync(dto.VenueId);
			if (division is null || venue is null)
			{
				return Result<TeamDto>.Invalid(
				"That division or venue doesn't exist.");
			}
			var team = new Team();
			dto.CopyFromDto(team);
			team.Division = division;
			team.Venue = venue;
			await _teams.AddAsync(team);
			await _teams.SaveChangesAsync();
			return Result<TeamDto>.Alright(team.TeamDTO());
		}
		public async Task<Result<TeamDto>> UpdateTeamAsync(int id,
		TeamSaveDto dto)
		{
			var team = await _teams.GetByIdAsync(id);
			if (team is null)
			{
				return Result<TeamDto>.NotFound($"Team {id} was not found.");
			}
			var division = await _divisions.GetByIdAsync(dto.DivId);
			var venue = await _venues.GetByIdAsync(dto.VenueId);
			if (division is null || venue is null)
			{
				return Result<TeamDto>.Invalid(
				"That division or venue doesn't exist.");
			}
			dto.CopyFromDto(team);
			team.Division = division;
			team.Venue = venue;
			_teams.Update(team);
			await _teams.SaveChangesAsync();
			return Result<TeamDto>.Alright(team.TeamDTO());
		}
		public async Task<Result<bool>> DeleteTeamAsync(int id)
		{
			var team = await _teams.GetByIdAsync(id);
			if (team is null)
			{
				return Result<bool>.NotFound($"Team {id} was not found.");
			}
			_teams.Remove(team);
			await _teams.SaveChangesAsync();
			return Result<bool>.Alright(true);
		}
	}
}
