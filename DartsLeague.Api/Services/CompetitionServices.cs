using DundalkDartsLeague.Api.Mappings;
using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Api.Repositories;
using DundalkDartsLeague.Shared.Dtos;

namespace DundalkDartsLeague.Api.Services
{
	public class CompetitionServices : ICompetitionsServices
	{
		private readonly ICompetitionRepository _competitions;
		private readonly IRepository<Season> _seasons;
		private readonly IRepository<Divisions> _divisions;
		public CompetitionServices(ICompetitionRepository competitions, IRepository<Season> seasons, IRepository<Divisions> divisions)
		{
			_competitions = competitions;
			_seasons = seasons;
			_divisions = divisions;
		}
		public async Task<List<CompetitionDto>> GetCompetitionsAsync(Shared.Enums.Competitions? type)
		{
			var competitions = type is null
			? await _competitions.GetAllAsync()
			: await _competitions.GetByTypeAsync(type.Value);
			return competitions.Select(c => c.CompDTO()).ToList();
		}
		public async Task<Result<CompetitionDto>> GetCompetitionByIdAsync(int id)
		{
			var competition = await _competitions.GetByIdAsync(id);
			if (competition is null)
			{
				return Result<CompetitionDto>.NotFound(
				$"Competition {id} was not found.");
			}
			return Result<CompetitionDto>.Alright(competition.CompDTO());
		}
		public async Task<Result<CompetitionDto>> CreateCompetitionAsync(CompetitionSaveDto dto)
		{
			var seasons = await _seasons.GetAllAsync();
			var season = seasons.FirstOrDefault(s => s.IsCurrent);
			if (season is null)
			{
				return Result<CompetitionDto>.Invalid(
				"There is no current season set up.");
			}
			var (error, division) = await CheckDivisionAsync(dto);
			if (error is not null)
			{
				return Result<CompetitionDto>.Invalid(error);
			}
			var competition = new Competitions();
			dto.CopyFromDto(competition);
			competition.Season = season;
			competition.Divisions = division;
			await _competitions.AddAsync(competition);
			await _competitions.SaveChangesAsync();
			return Result<CompetitionDto>.Alright(competition.CompDTO());
		}
		public async Task<Result<CompetitionDto>> UpdateCompetitionAsync(int id, CompetitionSaveDto dto)
		{
			var competition = await _competitions.GetByIdAsync(id);
			if (competition is null)
			{
				return Result<CompetitionDto>.NotFound(
				$"Competition {id} was not found.");
			}
			var (error, division) = await CheckDivisionAsync(dto);
			if (error is not null)
			{
				return Result<CompetitionDto>.Invalid(error);
			}
			dto.CopyFromDto(competition);
			competition.Divisions = division;
			_competitions.Update(competition);
			await _competitions.SaveChangesAsync();
			return Result<CompetitionDto>.Alright(competition.CompDTO());
		}
		public async Task<Result<bool>> DeleteCompetitionAsync(int id)
		{
			var competition = await _competitions.GetByIdAsync(id);
			if (competition is null)
			{
				return Result<bool>.NotFound(
				$"Competition {id} was not found.");
			}
			_competitions.Remove(competition);
			await _competitions.SaveChangesAsync();
			return Result<bool>.Alright(true);
		}
		
		private async Task<(string? Error, Divisions? Found)>
		CheckDivisionAsync(CompetitionSaveDto dto)
		{
			if (dto.DivisionId is null)
			{
				if (dto.Type == Shared.Enums.Competitions.League)
				{
					return ("A league competition needs a division.", null);
				}
				return (null, null);
			}
			var division = await _divisions.GetByIdAsync(dto.DivisionId.Value);
			if (division is null)
			{
				return ($"Division {dto.DivisionId} was not found.", null);
			}
			return (null, division);
		}
	}
}
