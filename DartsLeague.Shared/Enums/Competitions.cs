using System.Text.Json.Serialization;

namespace DundalkDartsLeague.Shared.Enums
{
[JsonConverter(typeof(JsonStringEnumConverter<Competitions>))]
public enum Competitions
	{
		League,
		Cup,
		Singles,
		Doubles
	}
}
