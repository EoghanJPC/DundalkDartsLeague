using DundalkDartsLeague.Api.Services;
using DundalkDartsLeague.Shared;
using DundalkDartsLeague.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DundalkDartsLeague.Api.Controllers
{
	[Route("api/divisions")]
	public class DivisionsController : ApiControllerBase
	{
		private readonly IDivisionService _divisions;
		private readonly ILeagueTableService _tables;
		public DivisionsController(IDivisionService divisions, ILeagueTableService tables)
		{
			_divisions = divisions;
			_tables = tables;
		}

		[HttpGet]
		public async Task<ActionResult<List<LeagueDivisionsDto>>> GetAll()
		{
			return Ok(await _divisions.GetDivisionsAsync());
		}

		[HttpGet("{id:int}")]
		public async Task<ActionResult<LeagueDivisionsDto>> GetById(int id)
		{
			return FromResult(await _divisions.GetDivisionByIdAsync(id));
		}

		[HttpGet("{id:int}/table")]
		public async Task<ActionResult<List<LeagueTableDto>>> GetTable(int id)
		{
			return FromResult(await _tables.GetLeagueTableAsync(id));
		}

		[HttpGet("{id:int}/player-stats")]
		public async Task<ActionResult<List<PlayerStatsDto>>> GetPlayerStats(int id)
		{
			return FromResult(await _tables.GetPlayerStatsAsync(id));
		}

		[HttpPost]
		[Authorize(Roles = Roles.LeagueAdmin)]
		public async Task<ActionResult<LeagueDivisionsDto>> Create(DivisionSaveDto dto)
		{
			var result = await _divisions.CreateDivisionAsync(dto);
			if (result.Status != Status.Alright)
			{
				return FromResult(result);
			}
			return CreatedAtAction(nameof(GetById),
			new { id = result.Data!.DivId }, result.Data);
		}

		[HttpPut("{id:int}")]
		[Authorize(Roles = Roles.LeagueAdmin)]
		public async Task<ActionResult<LeagueDivisionsDto>> Update(int id, DivisionSaveDto dto)
		{
			return FromResult(await _divisions.UpdateDivisionAsync(id, dto));
		}

		[HttpDelete("{id:int}")]
		[Authorize(Roles = Roles.LeagueAdmin)]
		public async Task<IActionResult> Delete(int id)
		{
			return NoContentOr(await _divisions.DeleteDivisionAsync(id));
		}
	}
}
