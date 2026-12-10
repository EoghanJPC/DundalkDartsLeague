using DundalkDartsLeague.Shared.Dtos;

namespace DundalkDartsLeague.Api.Services
{
	public interface IVenueService
	{
		Task<List<VenueDto>> GetVenuesAsync();
		Task<Result<VenueDto>> GetVenueByIdAsync(int id);
		Task<Result<VenueDto>> CreateVenueAsync(VenueSaveDto venueDto);
		Task<Result<VenueDto>> UpdateVenueAsync(int id, VenueSaveDto venueDto);
		Task<Result<bool>> DeleteVenueAsync(int id);
	}
}
