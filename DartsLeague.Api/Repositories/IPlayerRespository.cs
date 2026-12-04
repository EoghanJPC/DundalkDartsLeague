using DundalkDartsLeague.Api.Models;

namespace DundalkDartsLeague.Api.Repositories
{
	public interface IPlayerRespository : IRepository<Player>
	{
		Task <List<Player>> GetPlayersByTeamAsync(int teamId);
		Task <List<Player>> GetPlayersByIdAsync(List<int> playerIds);
	}
}
