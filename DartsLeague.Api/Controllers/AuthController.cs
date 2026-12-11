using System.Security.Claims;
using DundalkDartsLeague.Api.Services;
using DundalkDartsLeague.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mono.TextTemplating;

namespace DundalkDartsLeague.Api.Controllers
{
	[Route("api/auth")]
	public class AuthController : ApiControllerBase
	{
		private readonly IAuthServices _auth;
		public AuthController(IAuthServices auth)
		{
			_auth = auth;
		}

		[HttpPost("register")]
		public async Task<ActionResult<AuthResponseDto>> Register(
		RegisterDto dto)
		{
			return FromResult(await _auth.RegisterAsync(dto));
		}

		[HttpPost("login")]
		public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
		{
			return FromResult(await _auth.LoginAsync(dto));
		}

		[HttpGet("me")]
		[Authorize]
		public IActionResult Me()
		{
			return Ok(new
			{
				Email = User.Identity?.Name,
				Roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value),
				TeamId = CurrentTeamId
			});
		}
	}
}
