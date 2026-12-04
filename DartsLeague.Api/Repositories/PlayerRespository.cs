using DundalkDartsLeague.Api.Data;
using DundalkDartsLeague.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace DundalkDartsLeague.Api.Repositories
{
	public class PlayerRespository : Repository<Player>, IPlayerRespository
	{
		public PlayerRespository(LeagueDb context) : base(context)
		{
		}

		private IQueryable<Player> WithTeam()
		{
			return _dbSet.Include(p => p.Team);
		}
		public override async Task<List<Player>> GetAllAsync()
		{
			return await WithTeam()
			.OrderBy(p => p.LastName)
			.ThenBy(p => p.FirstName)
			.ToListAsync();
		}
		public override async Task<Player?> GetByIdAsync(int id)
		{
			return await WithTeam().FirstOrDefaultAsync(p => p.PlayerId == id);
		}
		public async Task<List<Player>> GetPlayersByTeamAsync(int teamId)
		{
			return await WithTeam()
			.Where(p => p.TeamId == teamId)
			.OrderBy(p => p.LastName)
			.ToListAsync();
		}
		public async Task<List<Player>> GetPlayersByIdAsync(List<int> ids)
		{
			return await _dbSet.Where(p => ids.Contains(p.PlayerId)).ToListAsync();
		}

	}
}
