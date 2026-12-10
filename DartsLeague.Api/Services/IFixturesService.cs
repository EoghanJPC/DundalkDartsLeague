using DundalkDartsLeague.Shared.Dtos;

namespace DundalkDartsLeague.Api.Services
{
	public interface IFixturesService
	{
		Task<List<FixtureDto>> GetFixturesAsync(int? CompetitionId);
		Task<List<FixtureDto>> GetUpcomingFixturesAsync(int? CompetitionId);
		Task<Result<FixtureDetailsDto>> GetFixtureByIdAsync(int id);
		Task<Result<FixtureDto>> CreateFixtureAsync(FixtureSaveDto fixture);
		Task<Result<FixtureDto>> UpdateFixtureAsync(int id, FixtureSaveDto fixture);
		Task<Result<bool>> DeleteFixtureAsync(int id);

		Task<Result<FixtureDetailsDto>> SubmitResultsAsync(int fixtureId, SubmitResultDto results, int? TeamId, bool isAdmin);
		Task<Result<FixtureDetailsDto>> ConfirmResultAsync(int fixtureId, int? TeamId, bool isAdmin);
		Task<Result<FixtureDetailsDto>> SetManOfTheMatchAsync(int fixtureId, MotmDto motm, int? TeamId, bool isAdmin);
	}
}
