using DundalkDartsLeague.Shared.Dtos;

namespace DundalkDartsLeague.Api.Services
{
	public interface IDivisionService
	{
		Task<List<LeagueDivisionsDto>> GetDivisionsAsync();
		Task<Result<LeagueDivisionsDto>> GetDivisionByIdAsync(int divisionId);
		Task<Result<LeagueDivisionsDto>> CreateDivisionAsync(DivisionSaveDto division);
		Task<Result<LeagueDivisionsDto>> UpdateDivisionAsync(int divisionId, DivisionSaveDto division);
		Task<Result<bool>> DeleteDivisionAsync(int divisionId);
	}
}
