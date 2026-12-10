using System.Security.Claims;
using System.Text;
using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Shared.Dtos;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace DundalkDartsLeague.Api.Services
{
	public class TokenService : ITokenService
	{
		private readonly IConfiguration _config;
		public TokenService(IConfiguration config)
		{
			_config = config;
		}
		public AuthResponseDto CreateToken(User user, IList<string> roles, int? teamId)
		{
			var claims = new List<Claim>
			{
				new Claim(ClaimTypes.NameIdentifier, user.Id),
				new Claim(ClaimTypes.Name, user.Email ?? string.Empty)
			};

			foreach (var role in roles)
			{
				claims.Add(new Claim(ClaimTypes.Role, role));
			}
			if (teamId is not null)
			{
				claims.Add(new Claim("teamId", teamId.Value.ToString()));
			}

			var key = new SymmetricSecurityKey(
			Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
			var expires = DateTime.UtcNow.AddHours(8);

			var descriptor = new SecurityTokenDescriptor
			{
				Subject = new ClaimsIdentity(claims),
				Expires = expires,
				Issuer = _config["Jwt:Issuer"],
				Audience = _config["Jwt:Audience"],
				SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
			};

			string token = new JsonWebTokenHandler().CreateToken(descriptor);

			return new AuthResponseDto
			{
				Token = token,
				ExpiresAt = expires,
				Email = user.Email ?? string.Empty,
				Roles = roles.ToList(),
				TeamId = teamId
			};
		}
	}
}
