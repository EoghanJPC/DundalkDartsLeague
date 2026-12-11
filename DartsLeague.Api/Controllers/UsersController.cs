using DundalkDartsLeague.Api.Services;
using DundalkDartsLeague.Shared;
using DundalkDartsLeague.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DundalkDartsLeague.Api.Controllers
{
	[Route("api/users")]
	[Authorize(Roles = Roles.LeagueAdmin)]
	public class UsersController : ApiControllerBase
	{
		private readonly IAuthServices _auth;
		public UsersController(IAuthServices auth)
		{
			_auth = auth;
		}

		[HttpPut("role")]
		public async Task<IActionResult> AssignRole(AssignRoleDto dto)
		{
			return NoContentOr(await _auth.AssignRolesAsync(dto));
		}
	}

}
