using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Shared.Dtos;

namespace DundalkDartsLeague.Api.Services
{
	public interface ITokenService
	{
		AuthResponseDto CreateToken (User user, IList<string> roles, int? TeamId);
	}
}
