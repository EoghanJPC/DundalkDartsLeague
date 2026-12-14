using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Api.Repositories;
namespace DartsLeague.Api.Repositories;

public interface IFixtureRepository : IRepository<Fixture>
{
	Task<List<Fixture>> GetByCompetitionAsync(int competitionId);
	Task<List<Fixture>> GetUpcomingAsync(int? divisionId);
	Task<List<Fixture>> GetCompletedLeagueFixturesAsync(int divisionId);
	Task<bool> TeamHasFixturesAsync(int teamId);
	Task<bool> PlayerIsInUseAsync(int playerId);
}

