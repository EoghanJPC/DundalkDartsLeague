namespace DundalkDartsLeague.Api.Services
{
	public enum Status
	{
		Alright,
		NotFound,
		Invalid,
		Forbidden,
		Unauthorized
	}

	public class Result<T>
	{
		public Status Status { get; private init; }
		public T? Data { get; private init; }
		public string? Error { get; private init; }
		
		public static Result<T> Alright(T data) => new() { Status = Status.Alright, Data = data };
		public static Result<T> NotFound(string error) => new() { Status = Status.NotFound, Error = error };
		public static Result<T> Invalid(string error) => new() { Status = Status.Invalid, Error = error };
		public static Result<T> Forbidden(string error) => new() { Status = Status.Forbidden, Error = error };
		public static Result<T> Unauthorized(string error) => new() { Status = Status.Unauthorized, Error = error };
	}
}
