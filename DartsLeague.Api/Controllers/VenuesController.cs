using DundalkDartsLeague.Api.Services;
using DundalkDartsLeague.Shared;
using DundalkDartsLeague.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DundalkDartsLeague.Api.Controllers
{
	[Route("api/venues")]
	public class VenuesController : ApiControllerBase
	{
		private readonly IVenueService _venues;
		public VenuesController(IVenueService venues)
		{
			_venues = venues;
		}
		[HttpGet]
		public async Task<ActionResult<List<VenueDto>>> GetAll()
		{
			return Ok(await _venues.GetVenuesAsync());
		}
		[HttpGet("{id:int}")]
		public async Task<ActionResult<VenueDto>> GetById(int id)
		{
			return FromResult(await _venues.GetVenueByIdAsync(id));
		}
		[HttpPost]
		[Authorize(Roles = Roles.LeagueAdmin)]
		public async Task<ActionResult<VenueDto>> Create(VenueSaveDto dto)
		{
			var result = await _venues.CreateVenueAsync(dto);
			if (result.Status != Status.Alright)
			{
				return FromResult(result);
			}
			return CreatedAtAction(nameof(GetById),
			new { id = result.Data!.VenueId }, result.Data);
		}
		[HttpPut("{id:int}")]
		[Authorize(Roles = Roles.LeagueAdmin)]
		public async Task<ActionResult<VenueDto>> Update(int id, VenueSaveDto dto)
		{
			return FromResult(await _venues.UpdateVenueAsync(id, dto));
		}
		[HttpDelete("{id:int}")]
		[Authorize(Roles = Roles.LeagueAdmin)]
		public async Task<IActionResult> Delete(int id)
		{
			return NoContentOr(await _venues.DeleteVenueAsync(id));
		}
	}
}
