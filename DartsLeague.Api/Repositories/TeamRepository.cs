using DundalkDartsLeague.Api.Data;
using DundalkDartsLeague.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DundalkDartsLeague.Api.Repositories
{
	public class TeamRepository : Repository<Team>, ITeamRepository
	{
		public TeamRepository(LeagueDb context) : base(context)
		{
		}

		private IQueryable<Team> WithDetails()
		{ 
			return _dbSet.Include(t => t.Division).Include(t => t.Venue);
		}
		public override async Task<List<Team>> GetAllAsync()
		{
			return await WithDetails().OrderBy(t => t.TeamName).ToListAsync();
		}
		public override async Task<Team?> GetByIdAsync(int id)
		{
			return await WithDetails().FirstOrDefaultAsync(t => t.TeamId == id);
		}
		public async Task<List<Team>> GetByDivisionIdAsync(int divisionId)
		{
			return await WithDetails()
				.Where(t => t.DivisionId == divisionId)
				.OrderBy(t => t.TeamName)
				.ToListAsync();
		}
	}
}
