using DundalkDartsLeague.Api.Mappings;
using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Api.Repositories;
using DundalkDartsLeague.Shared.Dtos;
using Mono.TextTemplating;

namespace DundalkDartsLeague.Api.Services
{
	public class PlayerService : IPlayerService
	{
		private readonly IPlayerRespository _players;
		private readonly ITeamRepository _teams;
		public PlayerService(IPlayerRespository players, ITeamRepository teams)
		{
			_players = players;

			_teams = teams;
		}
		private static bool CanManage(int teamId, int? callerTeamId, bool isAdmin)
		{
			return isAdmin || callerTeamId == teamId;
		}
		public async Task<List<PlayerDto>> GetPlayersAsync(int? teamId)
		{
			var players = teamId is null
			? await _players.GetAllAsync()
			: await _players.GetPlayersByTeamAsync(teamId.Value);
			return players.Select(p => p.PlayerDTO()).ToList();
		}
		public async Task<Result<PlayerDto>> GetPlayerByIdAsync(int playerId)
		{
			var player = await _players.GetByIdAsync(playerId);
			if (player is null)
			{
				return Result<PlayerDto>.NotFound(
				$"Player {playerId} was not found.");
			}
			return Result<PlayerDto>.Alright(player.PlayerDTO());
		}
		public async Task<Result<PlayerDto>> CreatePlayerAsync(PlayerSaveDto dto, int? TeamId, bool isAdmin)
		{
			var team = await _teams.GetByIdAsync(dto.TeamId);
			if (team is null)
			{
				return Result<PlayerDto>.NotFound(
				$"Team {dto.TeamId} was not found.");
			}
			if (!CanManage(team.TeamId, TeamId, isAdmin))
			{
				return Result<PlayerDto>.Forbidden(
				"Captains can only add players to their own team.");
			}
			var player = new Player();
			dto.CopyFromDto(player);
			player.Team = team;
			await _players.AddAsync(player);
			await _players.SaveChangesAsync();
			return Result<PlayerDto>.Alright(player.PlayerDTO());
		}
		public async Task<Result<PlayerDto>> UpdatePlayerAsync(int id, PlayerSaveDto dto, int? TeamId, bool isAdmin)
		{
			var player = await _players.GetByIdAsync(id);
			if (player is null)
			{
				return Result<PlayerDto>.NotFound(
				$"Player {id} was not found.");
			}
			
			if (!CanManage(player.TeamId, TeamId, isAdmin) || !CanManage(dto.TeamId, TeamId, isAdmin))
			{
				return Result<PlayerDto>.Forbidden(
				"Captains can only edit players on their own team.");
			}
			var team = await _teams.GetByIdAsync(dto.TeamId);
			if (team is null)
			{
				return Result<PlayerDto>.NotFound(
				$"Team {dto.TeamId} was not found.");
			}
			dto.CopyFromDto(player);
			player.Team = team;
			_players.Update(player);
			await _players.SaveChangesAsync();
			return Result<PlayerDto>.Alright(player.PlayerDTO());
		}
		public async Task<Result<bool>> DeletePlayerAsync(int id, int? TeamId, bool isAdmin)
		{
			var player = await _players.GetByIdAsync(id);
			if (player is null)
			{
				return Result<bool>.NotFound($"Player {id} was not found.");
			}
			if (!CanManage(player.TeamId, TeamId, isAdmin))
			{
				return Result<bool>.Forbidden(
				"Captains can only remove players from their own team.");
			}
			_players.Remove(player);
			await _players.SaveChangesAsync();
			return Result<bool>.Alright(true);
		}
	}

}
