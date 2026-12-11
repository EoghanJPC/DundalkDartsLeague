using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Shared.Dtos;

namespace DundalkDartsLeague.Api.Mappings
{
	public static class MappingExtension
	{
		public static LeagueDivisionsDto DivDTO(this Divisions d)
		{
			return new LeagueDivisionsDto
			{
				DivId = d.DivisionId,
				DivName = d.Name,
				BestOf = d.BestOf,
				WinPoints = d.PointsForWin,
				DrawPoints = d.PointsForDraw,
				SortOrder = d.SortOrder
			};
		}

		public static void CopyFromDto(this DivisionSaveDto dto, Divisions d)
		{
			d.Name = dto.DivName;
			d.BestOf = dto.BestOf;
			d.PointsForWin = dto.WinPoints;
			d.PointsForDraw = dto.DrawPoints;
			d.SortOrder = dto.SortOrder;
		}


		public static VenueDto VenDTO (this Venue v)
		{
			return new VenueDto
			{
				VenueId = v.VenueId,
				VenueName = v.VenueName,
				VenueAddress = v.VenueAddress
			};
		}

		public static void CopyFromDto(this VenueSaveDto dto, Venue v)
		{
			v.VenueName = dto.VenueName;
			v.VenueAddress = dto.VenueAddress;
		}


		public static TeamDto TeamDTO(this Team t)
		{
			return new TeamDto
			{
				TeamId = t.TeamId,
				TeamName = t.TeamName,
				DivId = t.DivisionId,
				DivName = t.Division?.Name ?? string.Empty,
				VenueId = t.VenueId,
				VenueName = t.Venue?.VenueName ?? string.Empty
			};
		}

		public static void CopyFromDto(this TeamSaveDto dto, Team t)
		{
			t.TeamName = dto.TeamName;
			t.DivisionId = dto.DivId;
			t.VenueId = dto.VenueId;
		}


		public static PlayerDto PlayerDTO(this Player p)
		{
			return new PlayerDto
			{
				PlayerId = p.PlayerId,
				FirstName= p.FirstName,
				LastName = p.LastName,
				TeamId = p.TeamId,
				TeamName = p.Team?.TeamName ?? string.Empty
			};
		}

		public static void CopyFromDto(this PlayerSaveDto dto, Player p)
		{
			p.FirstName = dto.FirstName;
			p.LastName = dto.LastName;
			p.TeamId = dto.TeamId;
		}


		public static CompetitionDto CompDTO(this Competitions m)
		{
			return new CompetitionDto
			{
				CompetitionId = m.CompetitionId,
				CompetitionName = m.CompetitionName,
				Type = m.Type,
				SeasonId = m.SeasonId,
				SeasonName = m.Season?.SeasonName ?? string.Empty,
				DivisionId = m.DivisionId,
				DivisionName = m.Divisions?.Name ?? string.Empty
			};
		}

		public static void CopyFromDto(this CompetitionSaveDto dto, Competitions m)
		{
			m.CompetitionName = dto.CompetitionName;
			m.Type = dto.Type;
			m.DivisionId = dto.DivisionId;
		}


		public static FixtureDto FixDTO(this Fixture f)
		{
			return FillFixture(new FixtureDto(), f);
		}

		public static FixtureDetailsDto FixDetDTO (this Fixture f)
		{
			var dto = FillFixture(new FixtureDetailsDto(), f);
			dto.HomePlayerMotm = f.HomeMotm?.FullName;
			dto.AwayPlayerMotm = f.AwayMotm?.FullName;
			dto.HomeCaptainSigned = f.HomeConfirmed is not null;
			dto.AwayCaptainSigned = f.AwayConfirmed is not null;
			dto.Games = f.Games
				.OrderBy(g => g.GameNumber)
				.Select(g => g.GameDTO())
				.ToList();
			return dto;
		}

		private static T FillFixture<T>(T dto, Fixture f) where T : FixtureDto
		{
			dto.FixtureId = f.FixtureId;
			dto.CompetitionId = f.CompetitionId;
			dto.CompetitionName = f.Competition?.CompetitionName ?? string.Empty;
			dto.MatchDay = f.FixtureDate;
			dto.HomeTeamId = f.HomeTeamId;
			dto.HomeTeamName = f.HomeTeam?.TeamName ?? string.Empty;
			dto.AwayTeamId = f.AwayTeamId;
			dto.AwayTeamName = f.AwayTeam?.TeamName ?? string.Empty;
			dto.VenueName = f.HomeTeam?.Venue?.VenueName ?? string.Empty;
			dto.status = f.status;
			dto.HomeScore = f.HomeGamesWon;
			dto.AwayScore = f.AwayGamesWon;
			return dto;
		}

		public static void CopyFromDto(this FixtureSaveDto dto, Fixture f)
		{
			f.CompetitionId = dto.CompetitionId;
			f.HomeTeamId = dto.HomeTeamId;
			f.AwayTeamId = dto.AwayTeamId;
			f.FixtureDate = dto.MatchDay;
			f.status = dto.Status;
		}


		public static GameDto GameDTO(this Game g)
		{
			return new GameDto
			{
				GameNumber = g.GameNumber,
				HomePlayerId = g.HomePlayerId,
				HomePlayerName = g.HomePlayer?.FullName ?? string.Empty,
				AwayPlayerId = g.AwayPlayerId,
				AwayPlayerName = g.AwayPlayer?.FullName ?? string.Empty,
				HomeLegs = g.HomeLegsWon,
				AwayLegs = g.AwayLegsWon
			};
		}
	}
}
