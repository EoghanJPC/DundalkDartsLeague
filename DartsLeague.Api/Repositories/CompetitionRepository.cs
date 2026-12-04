using DundalkDartsLeague.Api.Data;
using DundalkDartsLeague.Shared.Enums;
using Microsoft.EntityFrameworkCore;


namespace DundalkDartsLeague.Api.Repositories
{
	public class CompetitionRepository : Repository<Models.Competitions>, ICompetitionRepository
	{
		public CompetitionRepository(LeagueDb db) : base(db)
		{
		}
		private IQueryable<Models.Competitions> WithDetails()
		{
			return _dbSet.Include(c => c.Season).Include(c => c.Divisions);
		}
		public override async Task<List<Models.Competitions>> GetAllAsync()
		{
			return await WithDetails().OrderBy(c => c.CompetitionName).ToListAsync();
		}
		public override async Task<Models.Competitions?> GetByIdAsync(int id)
		{
			return await WithDetails().FirstOrDefaultAsync(c => c.CompetitionId == id);
		}
		public async Task<List<Models.Competitions>> GetByTypeAsync(Competitions type)
		{
			return await WithDetails()
			.Where(c => c.Type == type)
			.OrderBy(c => c.CompetitionName)
			.ToListAsync();
		}

	}
}
