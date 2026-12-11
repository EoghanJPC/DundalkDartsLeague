using DundalkDartsLeague.Api.Services;
using DundalkDartsLeague.Shared;
using DundalkDartsLeague.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mono.TextTemplating;

namespace DundalkDartsLeague.Api.Controllers
{
	[Route("api/players")]
	public class PlayersController : ApiControllerBase
	{
		private readonly IPlayerService _players;
		public PlayersController(IPlayerService players)
		{
			_players = players;
		}

		[HttpGet]
		public async Task<ActionResult<List<PlayerDto>>> GetAll([FromQuery] int? teamId)
		{
			return Ok(await _players.GetPlayersAsync(teamId));
		}

		[HttpGet("{id:int}")]
		public async Task<ActionResult<PlayerDto>> GetById(int id)
		{
			return FromResult(await _players.GetPlayerByIdAsync(id));
		}

		[HttpPost]
		[Authorize(Roles = Roles.AdminCap)]
		public async Task<ActionResult<PlayerDto>> Create(PlayerSaveDto dto)
		{
			var result = await _players.CreatePlayerAsync(dto, CurrentTeamId, IsAdmin);
			if (result.Status != Status.Alright)
			{
				return FromResult(result);
			}
			return CreatedAtAction(nameof(GetById),
			new { id = result.Data!.PlayerId }, result.Data);
		}

		[HttpPut("{id:int}")]
		[Authorize(Roles = Roles.AdminCap)]
		public async Task<ActionResult<PlayerDto>> Update(int id,
		PlayerSaveDto dto)
		{
			return FromResult(
			await _players.UpdatePlayerAsync(id, dto, CurrentTeamId, IsAdmin));
		}

		[HttpDelete("{id:int}")]
		[Authorize(Roles = Roles.AdminCap)]
		public async Task<IActionResult> Delete(int id)
		{
		return NoContentOr(
		await _players.DeletePlayerAsync(id, CurrentTeamId, IsAdmin));
		}
	}
}
