

using System.Text.Json.Serialization;

namespace DundalkDartsLeague.Shared.Enums
{
	[JsonConverter(typeof(JsonStringEnumConverter<Fixtures>))]
	public enum Fixtures
	{
		Scheduled,
		ToBeConfirmed,
		Completed,
		Postponed
	}
}
