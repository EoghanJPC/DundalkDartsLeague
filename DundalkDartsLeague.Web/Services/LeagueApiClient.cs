using System.Net.Http.Headers;
using System.Text.Json;
using DundalkDartsLeague.Shared.Dtos;

namespace DundalkDartsLeague.Web.Services
{
	public class LeagueApiClient
	{
		private readonly HttpClient _http;
		private readonly UserSession _session;

		public LeagueApiClient(HttpClient http, UserSession session)
		{
			_http = http;
			_session = session;
		}

		public async Task<List<LeagueDivisionsDto>> GetDivisionsAsync() =>
			await _http.GetFromJsonAsync<List<LeagueDivisionsDto>>("api/divisions") ?? new();

		public async Task<List<LeagueTableDto>> GetLeagueTableAsync(int divisionId) =>
			await _http.GetFromJsonAsync<List<LeagueTableDto>>($"api/divisions/{divisionId}/table") ?? new();

		public async Task<List<TeamDto>> GetTeamsAsync(int divisionId) =>
			await _http.GetFromJsonAsync<List<TeamDto>>($"api/teams?divisionId={divisionId}");

		public async Task<List<CompetitionDto>> GetCompetitionsAsync() =>
			await _http.GetFromJsonAsync<List<CompetitionDto>>("api/competitions") ?? new();

		public async Task<List<FixtureDto>> GetAllFixturesAsync() =>
			await _http.GetFromJsonAsync<List<FixtureDto>>("api/fixtures") ?? new();

		public async Task<List<VenueDto>> GetVenuesAsync() =>
			await _http.GetFromJsonAsync<List<VenueDto>>("api/venues") ?? new();

		public async Task<FixtureDetailsDto?> GetFixtureAsync(int fixtureId) =>
			await _http.GetFromJsonAsync<FixtureDetailsDto>($"api/fixtures/{fixtureId}");

		public async Task<TeamDto?> GetTeamAsync(int teamId)
		{
			var response = await _http.GetAsync($"api/teams/{teamId}");
			if (!response.IsSuccessStatusCode)
			{
				return null;
			}
			return await response.Content.ReadFromJsonAsync<TeamDto>();
		}

		public async Task<List<PlayerDto>> GetPlayersAsync(int teamId) =>
			await _http.GetFromJsonAsync<List<PlayerDto>>($"api/players?teamId={teamId}") ?? new();

		public async Task<List<PlayerStatsDto>> GetPlayerStatsAsync(int divisionId) =>
			await _http.GetFromJsonAsync<List<PlayerStatsDto>>($"api/divisions/{divisionId}/player-stats") ?? new();

		public async Task<string?> LoginAsync(LoginDto login)
		{
			var response = await _http.PostAsJsonAsync("api/auth/login", login);
			if (!response.IsSuccessStatusCode)
			{
				return "Wrong email or password.";
			}
			var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
			_session.SignIn(auth!);
			return null;
		}

		public Task<string?> CreateTeamAsync(TeamSaveDto team) =>
			SendAsync(HttpMethod.Post, "api/teams", team);

		public Task<string?> UpdateTeamAsync(int teamId, TeamSaveDto team) =>
			SendAsync(HttpMethod.Put, $"api/teams/{teamId}", team);

		public Task<string?> DeleteTeamAsync(int teamId) =>
			SendAsync(HttpMethod.Delete, $"api/teams/{teamId}", null);

		public Task<string?> CreatePlayerAsync(PlayerSaveDto player) =>
			SendAsync(HttpMethod.Post, "api/players", player);

		public Task<string?> DeletePlayerAsync(int playerId) =>
			SendAsync(HttpMethod.Delete, $"api/players/{playerId}", null);

		public Task<string?> SubmitResultAsync(int fixtureId, SubmitResultDto result) =>
			SendAsync(HttpMethod.Post, $"api/fixtures/{fixtureId}/result", result);

		public Task<string?> ConfirmResultAsync(int fixtureId) =>
			SendAsync(HttpMethod.Post, $"api/fixtures/{fixtureId}/confirm", null);

		private async Task<string?> SendAsync(HttpMethod method, string url, object? body)
		{
			using var request = new HttpRequestMessage(method, url);
			if (body is not null)
			{
				request.Content = JsonContent.Create(body);
			}
			request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _session.Token);

			var response = await _http.SendAsync(request);
			if (response.IsSuccessStatusCode)
			{
				return null;
			}

			try
			{
				var problem = await response.Content.ReadFromJsonAsync<ApiError>();
				if (!string.IsNullOrEmpty(problem?.Error))
				{
					return problem.Error;
				}
				if (problem?.Errors is not null)
				{
					return string.Join(" ", problem.Errors.SelectMany(e => e.Value));
				}
			}
			catch (JsonException)
			{
			}
			return $"The API refused that ({(int)response.StatusCode}). Are you a captain in this match?";
		}
		private record ApiError(string? Error, Dictionary<string, string[]>? Errors);
	}
}
