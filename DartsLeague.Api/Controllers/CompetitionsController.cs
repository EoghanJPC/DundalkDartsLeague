using DundalkDartsLeague.Api.Services;
using DundalkDartsLeague.Shared;
using DundalkDartsLeague.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mono.TextTemplating;

namespace DundalkDartsLeague.Api.Controllers
{
	[Route("api/competitions")]
	public class CompetitionsController : ApiControllerBase
	{
		private readonly ICompetitionsServices _competitions;
		public CompetitionsController(ICompetitionsServices competitions)
		{
			_competitions = competitions;
		}

		[HttpGet]
		public async Task<ActionResult<List<CompetitionDto>>> GetAll([FromQuery] Shared.Enums.Competitions? type)
		{
			return Ok(await _competitions.GetCompetitionsAsync(type));
		}

		[HttpGet("{id:int}")]
		public async Task<ActionResult<CompetitionDto>> GetById(int id)
		{
			return FromResult(await _competitions.GetCompetitionByIdAsync(id));
		}

		[HttpPost]
		[Authorize(Roles = Roles.LeagueAdmin)]
		public async Task<ActionResult<CompetitionDto>> Create(
		CompetitionSaveDto dto)
		{
			var result = await _competitions.CreateCompetitionAsync(dto);
			if (result.Status != Status.Alright)
			{
				return FromResult(result);
			}
			return CreatedAtAction(nameof(GetById),
			new { id = result.Data!.CompetitionId }, result.Data);
		}

		[HttpPut("{id:int}")]
		[Authorize(Roles = Roles.LeagueAdmin)]
		public async Task<ActionResult<CompetitionDto>> Update(int id,
		CompetitionSaveDto dto)
		{
			return FromResult(await _competitions.UpdateCompetitionAsync(id, dto));
		}

		[HttpDelete("{id:int}")]
		[Authorize(Roles = Roles.LeagueAdmin)]
		public async Task<IActionResult> Delete(int id)
		{
			return NoContentOr(await _competitions.DeleteCompetitionAsync(id));
		}
	}
}
