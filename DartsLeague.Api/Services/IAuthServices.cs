using DundalkDartsLeague.Shared.Dtos;

namespace DundalkDartsLeague.Api.Services
{
	public interface IAuthServices
	{
		Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto dto);
		Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto);
		Task<Result<bool>> AssignRolesAsync(AssignRoleDto dto);
	}
}
