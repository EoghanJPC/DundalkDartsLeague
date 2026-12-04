using DundalkDartsLeague.Api.Models;

namespace DundalkDartsLeague.Api.Repositories
{
	public interface ITeamRepository : IRepository<Team>
	{
		Task<List<Team>> GetByDivisionIdAsync(int divisionId);
	}
}
