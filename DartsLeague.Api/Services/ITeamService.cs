using DundalkDartsLeague.Shared.Dtos;

namespace DundalkDartsLeague.Api.Services
{
	public interface ITeamService
	{
		Task<List<TeamDto>> GetTeamsAsync(int? divisionId);
		Task<Result<TeamDto>> GetTeamByIdAsync(int teamId);
		Task<Result<TeamDto>> CreateTeamAsync(TeamSaveDto teamDto);
		Task<Result<TeamDto>> UpdateTeamAsync(int teamId, TeamSaveDto teamDto);
		Task<Result<bool>> DeleteTeamAsync(int teamId);
	}
}
