using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Api.Repositories;
using DundalkDartsLeague.Shared;
using DundalkDartsLeague.Shared.Dtos;
using Microsoft.AspNetCore.Identity;

namespace DundalkDartsLeague.Api.Services
{
	public class AuthServices : IAuthServices
	{
		private readonly UserManager<User> _users;
		private readonly IPlayerRespository _players;
		private readonly ITokenService _tokens;
		public AuthServices(UserManager<User> users, IPlayerRespository players, ITokenService tokens)
		{
			_users = users;
			_players = players;
			_tokens = tokens;
		}

		public async Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto dto)
		{
			var user = new User
			{
				UserName = dto.Email,
				Email = dto.Email
			};
			var result = await _users.CreateAsync(user, dto.Password);
			if (!result.Succeeded)
			{
				var problems = string.Join(" ",
				result.Errors.Select(e => e.Description));
				return Result<AuthResponseDto>.Invalid(problems);
			}
			await _users.AddToRoleAsync(user, Roles.User);
			return Result<AuthResponseDto>.Alright(await BuildTokenAsync(user));
		}
		public async Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto)
		{
			var user = await _users.FindByEmailAsync(dto.Email);
			if (user is null || !await _users.CheckPasswordAsync(user,
			dto.Password))
			{
				return Result<AuthResponseDto>.Unauthorized(
				"Wrong email or password.");
			}
			return Result<AuthResponseDto>.Alright(await BuildTokenAsync(user));
		}
		public async Task<Result<bool>> AssignRolesAsync(AssignRoleDto dto)
		{
			var user = await _users.FindByEmailAsync(dto.Email);
			if (user is null)
			{
				return Result<bool>.NotFound(
				$"No account uses {dto.Email}.");
			}
			if (dto.Role == Roles.TeamCaptain && dto.PlayerId is null)
			{
				return Result<bool>.Invalid("A captain must be linked to a player (send a PlayerId).");
			}
			if (dto.PlayerId is not null)
			{
				var player = await _players.GetByIdAsync(dto.PlayerId.Value);
				if (player is null)
				{
					return Result<bool>.NotFound($"Player {dto.PlayerId} was not found.");
				}
				user.PlayerId = player.PlayerId;
				await _users.UpdateAsync(user);
			}
			var currentRoles = await _users.GetRolesAsync(user);

			await _users.RemoveFromRolesAsync(user, currentRoles);
			await _users.AddToRoleAsync(user, dto.Role);
			return Result<bool>.Alright(true);
		}
		private async Task<AuthResponseDto> BuildTokenAsync(User user)
		{
			var roles = await _users.GetRolesAsync(user);
			int? teamId = null;
			if (user.PlayerId is not null)
			{
				var player = await _players.GetByIdAsync(user.PlayerId.Value);
				teamId = player?.TeamId;
			}
			return _tokens.CreateToken(user, roles, teamId);
		}
	}
}
