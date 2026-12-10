using DundalkDartsLeague.Shared.Dtos;

namespace DundalkDartsLeague.Api.Services
{
	public interface IPlayerService
	{
		Task<List<PlayerDto>> GetPlayersAsync(int? teamId);
		Task<Result<PlayerDto>> GetPlayerByIdAsync(int playerId);
		Task<Result<PlayerDto>> CreatePlayerAsync(PlayerDto playerDto, int? TeamId, bool isAdmin);
		Task<Result<PlayerDto>> UpdatePlayerAsync(int playerId, PlayerDto playerDto, int? TeamId, bool isAdmin);
		Task<Result<PlayerDto>> DeletePlayerAsync(int playerId, int? TeamId, bool isAdmin);
	}
}
