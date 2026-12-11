

using System.ComponentModel.DataAnnotations;

namespace DundalkDartsLeague.Shared.Dtos
{
	public class GameDto
	{
		public int GameNumber { get; set; }
		public int HomePlayerId { get; set; }
		public string HomePlayerName { get; set; }
		public int AwayPlayerId { get; set; }
		public string AwayPlayerName { get; set; }
		public int HomeLegs { get; set; }
		public int AwayLegs { get; set; }
	}

	public class GameResultDto
	{
		[Range (1, 6)]
		public int GameNumber { get; set; }

		[Range (0, int.MaxValue)]
		public int HomePlayerId { get; set; }

		[Range (0, int.MaxValue)]
		public int AwayPlayerId { get; set; }

		[Range(0,5)]
		public int HomeLegs { get; set; }

		[Range(0, 5)]
		public int AwayLegs { get; set; }
	}

	public class SubmitResultDto 
	{
		[Length(1, 6)]
		public List<GameResultDto> GameResults { get; set; } = new();
	}

	public class MotmDto
	{
		[Range(1, int.MaxValue)]
		public int PlayerId { get; set; }
	}
}
