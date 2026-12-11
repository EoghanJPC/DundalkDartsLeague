using DundalkDartsLeague.Shared.Dtos;

namespace DundalkDartsLeague.Web.Services
{
	public class LeagueApiClient
	{
		private readonly HttpClient _http;
		public LeagueApiClient(HttpClient http)
		{
			_http = http;
		}
		public async Task<List<LeagueDivisionsDto>> GetDivisionsAsync()
		{
			return await _http.GetFromJsonAsync<List<LeagueDivisionsDto>>("api/divisions") ?? new List<LeagueDivisionsDto>();
		}
		public async Task<List<LeagueTableDto>> GetLeagueTableAsync(int divisionId)
		{
			return await _http.GetFromJsonAsync<List<LeagueTableDto>>($"api/divisions/{divisionId}/table") ?? new List<LeagueTableDto>();
		}
		public async Task<List<FixtureDto>> GetUpcomingFixturesAsync()
		{
			return await _http.GetFromJsonAsync<List<FixtureDto>>("api/fixtures/upcoming") ?? new List<FixtureDto>();
		}
		public async Task<List<CompetitionDto>> GetCompetitionsAsync()
		{
			return await _http.GetFromJsonAsync<List<CompetitionDto>>("api/competitions") ?? new List<CompetitionDto>();
		}
	}
}
