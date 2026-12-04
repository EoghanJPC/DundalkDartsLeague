using DundalkDartsLeague.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace DundalkDartsLeague.Api.Repositories
{
	public class Repository<T> : IRepository<T> where T : class
	{
		protected readonly LeagueDb _context;
		protected readonly DbSet<T> _dbSet;

		public Repository(LeagueDb context)
		{
			_context = context;
			_dbSet = _context.Set<T>();
		}

		public async Task<List<T>> GetAllAsynce()
		{
			return await _dbSet.ToListAsync();
		}

		public async Task<List<T>> GetAllAsync()
		{
			return await _dbSet.ToListAsync();
		}

		public async Task<T?> GetByIdAsync(int id)
		{
			return await _dbSet.FindAsync(id);
		}

		public async Task AddAsync(T entity)
		{
			await _dbSet.AddAsync(entity);
		}

		public void Update(T entity)
		{
			_dbSet.Update(entity);
		}

		public void Remove(T entity)
		{
			_dbSet.Remove(entity);
		}

		public async Task SaveChangesAsync()
		{
			await _context.SaveChangesAsync();
		}
	}
}
