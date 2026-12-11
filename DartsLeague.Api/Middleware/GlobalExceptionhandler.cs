using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DundalkDartsLeague.Api.Middleware
{
	public class GlobalExceptionhandler : IExceptionHandler
	{
		private readonly ILogger<GlobalExceptionhandler> _logger;

		public GlobalExceptionhandler (ILogger<GlobalExceptionhandler> logger)
		{
			_logger = logger;
		}

		public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception ex, CancellationToken canToken)
		{
			_logger.LogError(ex, "Unhandled Error");

			var problem = new ProblemDetails();

			if(ex is DbUpdateException)
			{
				problem.Status = StatusCodes.Status409Conflict;
				problem.Title = "That change clashes with data already saved " + "(for example, the item is still in use).";
			}

			else
			{
				problem.Status = StatusCodes.Status500InternalServerError;
				problem.Title = "Something went wrong on the server.";
			}

			httpContext.Response.StatusCode = problem.Status.Value;
			await httpContext.Response.WriteAsJsonAsync(problem, canToken);
			return true; 

		}
	}
}
