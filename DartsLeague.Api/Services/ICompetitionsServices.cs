using DundalkDartsLeague.Shared.Dtos;
using DundalkDartsLeague.Shared.Enums;

namespace DundalkDartsLeague.Api.Services
{
	public interface ICompetitionsServices
	{
		Task<List<CompetitionDto>> GetCompetitionsAsync(Competitions? competitionType);
		Task<Result<CompetitionDto>> GetCompetitionByIdAsync(int competitionId);
		Task<Result<CompetitionDto>> CreateCompetitionAsync(CompetitionSaveDto competitionDto);
		Task<Result<CompetitionDto>> UpdateCompetitionAsync(int competitionId, CompetitionSaveDto competitionDto);
		Task<Result<bool>> DeleteCompetitionAsync(int competitionId);
	}
}
