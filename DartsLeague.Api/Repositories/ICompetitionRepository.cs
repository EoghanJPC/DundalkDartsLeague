
using DundalkDartsLeague.Shared.Enums;

namespace DundalkDartsLeague.Api.Repositories
{
	public interface ICompetitionRepository : IRepository<Models.Competitions>
	{
		Task<List<Models.Competitions>> GetByTypeAsync(Competitions type);

	}
}
