
using DundalkDartsLeague.Api.Mappings;
using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Api.Repositories;
using DundalkDartsLeague.Api.Services;
using DundalkDartsLeague.Shared.Dtos;

namespace DartsLeague.Api.Services;

public class DivisionService : IDivisionService
{
	private readonly IRepository<Divisions> _divisions;
	public DivisionService(IRepository<Divisions> divisions)
	{
		_divisions = divisions;
	}
	public async Task<List<LeagueDivisionsDto>> GetDivisionsAsync()
	{
		var divisions = await _divisions.GetAllAsync();
		return divisions
		.OrderBy(d => d.SortOrder)
		.Select(d => d.DivDTO())
		.ToList();
	}
	public async Task<Result<LeagueDivisionsDto>> GetDivisionByIdAsync(int id)
	{
		var division = await _divisions.GetByIdAsync(id);
		if (division is null)
		{
			return Result<LeagueDivisionsDto>.NotFound(
			$"Division {id} was not found.");
		}
		return Result<LeagueDivisionsDto>.Alright(division.DivDTO());
	}
	public async Task<Result<LeagueDivisionsDto>> CreateDivisionAsync(DivisionSaveDto dto)
	{
		var division = new Divisions();
		dto.CopyFromDto(division);
		await _divisions.AddAsync(division);
		await _divisions.SaveChangesAsync();
		return Result<LeagueDivisionsDto>.Alright(division.DivDTO());
	}
	public async Task<Result<LeagueDivisionsDto>> UpdateDivisionAsync(int id, DivisionSaveDto dto)
	{
		var division = await _divisions.GetByIdAsync(id);
		if (division is null)
		{
			return Result<LeagueDivisionsDto>.NotFound(
			$"Division {id} was not found.");
		}
		dto.CopyFromDto(division);
		_divisions.Update(division);
		await _divisions.SaveChangesAsync();
		return Result<LeagueDivisionsDto>.Alright(division.DivDTO());
	}
	public async Task<Result<bool>> DeleteDivisionAsync(int divisionId)
	{
		var division = await _divisions.GetByIdAsync(divisionId);
		if (division is null)
		{
			return Result<bool>.NotFound(
			$"Division {divisionId} was not found.");
		}
		_divisions.Remove(division);
		await _divisions.SaveChangesAsync();
		return Result<bool>.Alright(true);
	}
}
