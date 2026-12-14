using DartsLeague.Api.Repositories;
using DundalkDartsLeague.Api.Data;
using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace DundalkDartsLeague.Api.Repositories
{
	public class FixturesRepository : Repository<Fixture>, IFixtureRepository
	{
		public FixturesRepository(LeagueDb db) : base(db)
		{
		}
		private IQueryable<Fixture> WithTeams()
		{
			return _dbSet
			.Include(f => f.Competition)
			.Include(f => f.HomeTeam).ThenInclude(t => t.Venue)
			.Include(f => f.AwayTeam);
		}
		public override async Task<List<Fixture>> GetAllAsync()
		{
			return await WithTeams().OrderBy(f => f.FixtureDate).ToListAsync();
		}
		public override async Task<Fixture?> GetByIdAsync(int id)
		{
			return await WithTeams()
			.Include(f => f.Competition).ThenInclude(c => c.Divisions)
			.Include(f => f.Games).ThenInclude(g => g.HomePlayer)
			.Include(f => f.Games).ThenInclude(g => g.AwayPlayer)
			.Include(f => f.HomeMotm)
			.Include(f => f.AwayMotm)
			.FirstOrDefaultAsync(f => f.FixtureId == id);
		}
		public async Task<List<Fixture>> GetByCompetitionAsync(int competitionId)
		{
			return await WithTeams()
			.Where(f => f.CompetitionId == competitionId)
			.OrderBy(f => f.FixtureDate)
			.ToListAsync();
		}
		public async Task<List<Fixture>> GetUpcomingAsync(int? divisionId)
		{
			var query = WithTeams().Where(f =>
			f.FixtureDate >= DateTime.Today &&
			f.status != Fixtures.Completed);
			if (divisionId is not null)
			{
				query = query.Where(f => f.Competition.DivisionId == divisionId);
			}
			return await query.OrderBy(f => f.FixtureDate).ToListAsync();
		}

		public async Task<List<Fixture>> GetCompletedLeagueFixturesAsync(int divisionId)
		{
			return await _dbSet
				.Include(f => f.HomeTeam)
				.Include(f => f.AwayTeam)
				.Include(f => f.Games).ThenInclude(g => g.HomePlayer)
				.Include(f => f.Games).ThenInclude(g => g.AwayPlayer)
				.Where(f => f.status == Fixtures.Completed)
				.Include(f => f.Games)
				.Where(f => f.status == Fixtures.Completed
					&& f.Competition.Type == Shared.Enums.Competitions.League
					&& f.Competition.DivisionId == divisionId)
				.ToListAsync();
		}

		public async Task<bool> TeamHasFixturesAsync(int teamId)
		{
			return await _dbSet.AnyAsync(f => f.HomeTeamId == teamId || f.AwayTeamId == teamId);
		}

		public async Task<bool> PlayerIsInUseAsync(int playerId)
		{
			return await _context.Set<Game>().AnyAsync(g => g.HomePlayerId == playerId || g.AwayPlayerId == playerId)
				|| await _dbSet.AnyAsync(f => f.HomeMotmId == playerId || f.AwayMotmId == playerId)
				|| await _context.Users.AnyAsync(u => u.PlayerId == playerId);
		}
	}
}
