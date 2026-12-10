using DundalkDartsLeague.Api.Services;
using DundalkDartsLeague.Shared;
using Microsoft.AspNetCore.Mvc;

namespace DundalkDartsLeague.Api.Controllers
{
	[ApiController]
	public abstract class ApiControllerBase : ControllerBase
	{
		protected ActionResult<T> FromResult<T>(Result<T> result)
		{
			return result.Status switch
			{
				Status.Alright => Ok(result.Data),
				Status.NotFound => NotFound(new { error = result.Error }),
				Status.Unauthorized => Unauthorized(new { error = result.Error }),
				Status.Forbidden => StatusCode(StatusCodes.Status403Forbidden, new { error = result.Error }), _ => BadRequest(new { error = result.Error })

			};
		}
		protected IActionResult NoContentOr(Result<bool> result)
		{
			if (result.Status == Status.Alright)
			{
				return NoContent();
			}
			return FromResult(result).Result!;
		}
		protected bool IsAdmin => User.IsInRole(Roles.LeagueAdmin);
		protected int? CurrentTeamId
		{
			get
			{
				var value = User.FindFirst("teamId")?.Value;
				if (int.TryParse(value, out var teamId))
				{
					return teamId;
				}
				return null;
			}
		}

	}
}
