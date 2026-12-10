using DundalkDartsLeague.Api.Mappings;
using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Api.Repositories;
using DundalkDartsLeague.Shared.Dtos;

namespace DundalkDartsLeague.Api.Services
{
	public class VenueService : IVenueService
	{
		private readonly IRepository<Venue> _venues;
		public VenueService(IRepository<Venue> venues)
		{
			_venues = venues;
		}
		public async Task<List<VenueDto>> GetVenuesAsync()
		{
			var venues = await _venues.GetAllAsync();
			return venues.OrderBy(v => v.VenueName).Select(v => v.VenDTO()).ToList();
		}
		public async Task<Result<VenueDto>> GetVenueByIdAsync(int id)
		{
			var venue = await _venues.GetByIdAsync(id);
			if (venue is null)
			{
				return Result<VenueDto>.NotFound(
				$"Venue {id} was not found.");
			}
			return Result<VenueDto>.Alright(venue.VenDTO());
		}
		public async Task<Result<VenueDto>> CreateVenueAsync(VenueSaveDto dto)
		{
			var venue = new Venue();
			dto.CopyFromDto(venue);
			await _venues.AddAsync(venue);
			await _venues.SaveChangesAsync();
			return Result<VenueDto>.Alright(venue.VenDTO());
		}
		public async Task<Result<VenueDto>> UpdateVenueAsync(int id, VenueSaveDto dto)
		{
			var venue = await _venues.GetByIdAsync(id);
			if (venue is null)
			{
				return Result<VenueDto>.NotFound(
				$"Venue {id} was not found.");
			}
			dto.CopyFromDto(venue);
			_venues.Update(venue);
			await _venues.SaveChangesAsync();
			return Result<VenueDto>.Alright(venue.VenDTO());
		}
		public async Task<Result<bool>> DeleteVenueAsync(int id)
		{
			var venue = await _venues.GetByIdAsync(id);
			if (venue is null)
			{
				return Result<bool>.NotFound($"Venue {id} was not found.");
			}
			_venues.Remove(venue);
			await _venues.SaveChangesAsync();
			return Result<bool>.Alright(true);
		}
	}
}
