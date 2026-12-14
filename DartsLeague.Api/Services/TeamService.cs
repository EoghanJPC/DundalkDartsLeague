using DartsLeague.Api.Repositories;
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
		private readonly IFixtureRepository _fixtures;

		public TeamService(ITeamRepository teams, IRepository<Divisions> divisions, IRepository<Venue> venues, IFixtureRepository fixtures)
		{
			_teams = teams;
			_divisions = divisions;
			_venues = venues;
			_fixtures = fixtures;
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
			if (await NameTakenAsync(dto.TeamName))
			{
				return Result<TeamDto>.Invalid($"There's already a team called {dto.TeamName}.");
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
			if (await NameTakenAsync(dto.TeamName, id))
			{
				return Result<TeamDto>.Invalid($"There's already a team called {dto.TeamName}.");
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
			if (await _fixtures.TeamHasFixturesAsync(id))
			{
				return Result<bool>.Invalid($"{team.TeamName} already has fixtures, so it can't be deleted. You can move it to another division instead.");
			}
			_teams.Remove(team);
			await _teams.SaveChangesAsync();
			return Result<bool>.Alright(true);
		}

		private async Task<bool> NameTakenAsync(string name, int? exceptTeamId = null)
		{
			var all = await _teams.GetAllAsync();
			return all.Any(t => t.TeamId != exceptTeamId &&
				t.TeamName.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));
		}
	}
}
