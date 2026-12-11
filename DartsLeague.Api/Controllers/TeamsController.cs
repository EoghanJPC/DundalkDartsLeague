using DundalkDartsLeague.Api.Services;
using DundalkDartsLeague.Shared;
using DundalkDartsLeague.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mono.TextTemplating;

namespace DundalkDartsLeague.Api.Controllers
{
	[Route("api/teams")]
	public class TeamsController : ApiControllerBase
	{
		private readonly ITeamService _teams;
		public TeamsController(ITeamService teams)
		{
			_teams = teams;
		}
		[HttpGet]
		public async Task<ActionResult<List<TeamDto>>> GetAll([FromQuery] int? divisionId)
		{
			return Ok(await _teams.GetTeamsAsync(divisionId));
		}

		[HttpGet("{id:int}")]
		public async Task<ActionResult<TeamDto>> GetById(int id)
		{
			return FromResult(await _teams.GetTeamByIdAsync(id));
		}

		[HttpPost]
		[Authorize(Roles = Roles.LeagueAdmin)]
		public async Task<ActionResult<TeamDto>> Create(TeamSaveDto dto)
		{
			var result = await _teams.CreateTeamAsync(dto);
			if (result.Status != Status.Alright)
			{
				return FromResult(result);
			}
			return CreatedAtAction(nameof(GetById),
			new { id = result.Data!.TeamId }, result.Data);
		}

		[HttpPut("{id:int}")]
		[Authorize(Roles = Roles.LeagueAdmin)]
		public async Task<ActionResult<TeamDto>> Update(int id, TeamSaveDto dto)
		{
			return FromResult(await _teams.UpdateTeamAsync(id, dto));
		}

		[HttpDelete("{id:int}")]
		[Authorize(Roles = Roles.LeagueAdmin)]
		public async Task<IActionResult> Delete(int id)
		{
			return NoContentOr(await _teams.DeleteTeamAsync(id));
		}
	}
}
