using DundalkDartsLeague.Shared.Dtos;

namespace DundalkDartsLeague.Api.Services
{
	public interface ILeagueTableService
	{
		Task<Result<List<LeagueTableDto>>> GetLeagueTableAsync(int DivisionId);
		Task<Result<List<PlayerStatsDto>>> GetPlayerStatsAsync(int divisionId);
	}
}
