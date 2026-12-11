using DundalkDartsLeague.Api.Services;
using DundalkDartsLeague.Shared;
using DundalkDartsLeague.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DundalkDartsLeague.Api.Controllers
{
	[Route("api/fixtures")]
	public class FixturesController : ApiControllerBase
	{
		private readonly IFixturesService _fixtures;
		public FixturesController(IFixturesService fixtures)
		{
			_fixtures = fixtures;
		}
		[HttpGet]
		public async Task<ActionResult<List<FixtureDto>>> GetAll([FromQuery] int? competitionId)
		{
			return Ok(await _fixtures.GetFixturesAsync(competitionId));
		}

		[HttpGet("upcoming")]
		public async Task<ActionResult<List<FixtureDto>>> GetUpcoming([FromQuery] int? divisionId)
		{
			return Ok(await _fixtures.GetUpcomingFixturesAsync(divisionId));
		}

		[HttpGet("{id:int}")]
		public async Task<ActionResult<FixtureDetailsDto>> GetById(int id)
		{
			return FromResult(await _fixtures.GetFixtureByIdAsync(id));
		}

		[HttpPost]
		[Authorize(Roles = Roles.LeagueAdmin)]
		public async Task<ActionResult<FixtureDto>> Create(FixtureSaveDto dto)
		{
			var result = await _fixtures.CreateFixtureAsync(dto);
			if (result.Status != Status.Alright)
			{
				return FromResult(result);
			}
			return CreatedAtAction(nameof(GetById),
			new { id = result.Data!.FixtureId }, result.Data);
		}

		[HttpPut("{id:int}")]
		[Authorize(Roles = Roles.LeagueAdmin)]
		public async Task<ActionResult<FixtureDto>> Update(int id, FixtureSaveDto dto)
		{
			return FromResult(await _fixtures.UpdateFixtureAsync(id, dto));
		}

		[HttpDelete("{id:int}")]
		[Authorize(Roles = Roles.LeagueAdmin)]
		public async Task<IActionResult> Delete(int id)
		{
			return NoContentOr(await _fixtures.DeleteFixtureAsync(id));
		}


		[HttpPost("{id:int}/result")]
		[Authorize(Roles = Roles.AdminCap)]
		public async Task<ActionResult<FixtureDetailsDto>> SubmitResult(int id,
		SubmitResultDto dto)
		{
			return FromResult(await _fixtures.SubmitResultsAsync(id, dto, CurrentTeamId, IsAdmin));
		}

		[HttpPost("{id:int}/confirm")]
		[Authorize(Roles = Roles.AdminCap)]
		public async Task<ActionResult<FixtureDetailsDto>> Confirm(int id)
		{
			return FromResult(await _fixtures.ConfirmResultAsync(id, CurrentTeamId, IsAdmin));
		}

		[HttpPut("{id:int}/motm")]
		[Authorize(Roles = Roles.AdminCap)]
		public async Task<ActionResult<FixtureDetailsDto>> SetManOfMatch(int id,
		MotmDto dto)
		{
			return FromResult(await _fixtures.SetManOfTheMatchAsync(id, dto, CurrentTeamId, IsAdmin));
		}
	}
}
