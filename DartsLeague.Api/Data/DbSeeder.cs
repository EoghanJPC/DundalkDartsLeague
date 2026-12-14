using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DundalkDartsLeague.Api.Data
{
	public static class DbSeeder
	{
		public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
		{
			var db = services.GetRequiredService<LeagueDb>();
			var userManager = services.GetRequiredService<UserManager<User>>();
			var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

			await db.Database.MigrateAsync();

			foreach (var role in Roles.AllRoles)
			{
				if (!await roleManager.RoleExistsAsync(role))
				{
					await roleManager.CreateAsync(new IdentityRole(role));
				}
			}
			await CreateAdminAsync(userManager, config);

			if (await db.Divisions.AnyAsync())
			{
				return;
			}

			if (await db.Divisions.AnyAsync())
			{
				await CreateCaptainAsync(db, userManager, config, "SeedCaptain1");
				await CreateCaptainAsync(db, userManager, config, "SeedCaptain2");
				return;
			}

			

			var season = new Season { SeasonName = "2026 / 2027", IsCurrent = true };

			var premier = new Divisions
			{
				Name = "Premier",
				BestOf = 5,
				PointsForWin = 2,
				PointsForDraw = 1,
				SortOrder = 1
			};
			var division1 = new Divisions
			{
				Name = "Division 1",
				BestOf = 5,
				PointsForWin = 2,
				PointsForDraw = 1,
				SortOrder = 2
			};
			var division2 = new Divisions
			{
				Name = "Division 2",
				BestOf = 3,
				PointsForWin = 2,
				PointsForDraw = 1,
				SortOrder = 3
			};


			var venues = new List<Venue>
			{
				new() { VenueName = "Uncle Tom's Cabin", VenueAddress = "Blackrock Main Street" },
				new() { VenueName = "The Punters", VenueAddress = "95 Park Street, Townparks" },
				new() { VenueName = "The Northend Bar", VenueAddress = "91 Bridge Street, Townparks" },
				new() { VenueName = "The Bodhran", VenueAddress = "84 Bridge Street, Townparks" },
				new() { VenueName = "The Commercial Club", VenueAddress = "4/5 Earl Street" },
				new() { VenueName = "The Avenue Inn", VenueAddress = "Unit 7/8, Greenacres Shopping Centre, The Long Avenue, Marshes Lower" },
				new() { VenueName = "Callans HBO", VenueAddress = "Philipstown, Hackballscross" },
				new() { VenueName = "Proper", VenueAddress = "99 Clanbrassil Street, Townparks" },
				new() { VenueName = "The Clans", VenueAddress = "Ecco Road, Demesne" },
				new() { VenueName = "Corbetts", VenueAddress = "11 Seatown, Townparks" },
				new() { VenueName = "Courtneys Bar", VenueAddress = "4 Park St, Townparks" },
				new() { VenueName = "The Lisdoo", VenueAddress = "Newry Rd, Lisdoo" }
			};
			var teams = new List<Team>
			{
				NewTeam("Avenue Inn", premier, venues[5]),
				NewTeam("Bodhran Hawks", premier, venues[3]),
				NewTeam("Commercial", premier, venues[4]),
				NewTeam("The Commerical", premier, venues[4]),
				NewTeam("The Northend", premier, venues[2]),
				NewTeam("The Punters", premier, venues[1]),
				NewTeam("Uncle Toms", premier, venues[0]),
				
				NewTeam("Callans 4 All", division1, venues[6]),
				NewTeam("Callans HBX", division1, venues[6]),
				NewTeam("Corbetts Craicheads", division1, venues[9]),
				NewTeam("Northend Sharks", division1, venues[2]),
				NewTeam("Proper", division1, venues[7]),
				NewTeam("The Clans", division1, venues[8]),
				NewTeam("Uncle Tom's Cabin", division1, venues[0]),

				NewTeam("Bodhran Bandits 26", division2, venues[3]),
				NewTeam("Commercial 26ers", division2, venues[4]),
				NewTeam("Courtneys26", division2, venues[10]),
				NewTeam("Lisdoo Liars", division2, venues[11]),
				NewTeam("Northend Bullys 26", division2, venues[2]),
				NewTeam("Northend Cobras", division2, venues[2]),
				NewTeam("Proper D.C.", division2, venues[7]),
				NewTeam("Punters Pumas", division2, venues[1])
			};

			AddSamplePlayers(teams);

			var competitions = new List<Models.Competitions>
			{
				NewCompetition("Premier League", Shared.Enums.Competitions.League, season, premier),
				NewCompetition("Division 1 League", Shared.Enums.Competitions.League, season, division1),
				NewCompetition("Division 2 League", Shared.Enums.Competitions.League, season, division2),
				NewCompetition("Memorial Cup", Shared.Enums.Competitions.Cup, season, null),
				NewCompetition("Singles", Shared.Enums.Competitions.Singles, season, null),
				NewCompetition("Doubles", Shared.Enums.Competitions.Doubles, season, null)
			};

			var fixtures = new List<Fixture>();
			var leagueDivisions = new[] { premier, division1, division2 };
			for (int d = 0; d < 3; d++)
			{
				var divisionTeams = teams.Where(t => t.Division == leagueDivisions[d]).ToList();
				fixtures.AddRange(RoundRobin(competitions[d], divisionTeams));
			}

			db.Teams.AddRange(teams);
			db.Competitions.AddRange(competitions);
			db.Fixtures.AddRange(fixtures);
			await db.SaveChangesAsync();

			await CreateCaptainAsync(db, userManager, config, "SeedCaptain1");
			await CreateCaptainAsync(db, userManager, config, "SeedCaptain2");
		}

		private static async Task CreateAdminAsync(UserManager<User> userManager, IConfiguration config)
		{
			var email = config["SeedAdmin:Email"];
			var password = config["SeedAdmin:Password"];

			if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
			{
				Console.WriteLine("SeedAdmin:Email or SeedAdmin:Password is missing from User Secrets, so no admin was made.");
				return;
			}

			var admin = await userManager.FindByEmailAsync(email);

			if (admin is null)
			{
				admin = new User { UserName = email, Email = email, EmailConfirmed = true };
				var created = await userManager.CreateAsync(admin, password);
				if (!created.Succeeded)
				{
					Console.WriteLine("Couldn't create the admin: " +
						string.Join(" ", created.Errors.Select(e => e.Description)));
					return;
				}
			}
			else
			{
				await userManager.RemovePasswordAsync(admin);
				var reset = await userManager.AddPasswordAsync(admin, password);
				if (!reset.Succeeded)
				{
					Console.WriteLine("Couldn't reset the admin password: " +
						string.Join(" ", reset.Errors.Select(e => e.Description)));
				}
			}
			if (!await userManager.CheckPasswordAsync(admin, password))
			{
				throw new InvalidOperationException("The admin exists but the password still doesn't match.");
			}

			if (!await userManager.IsInRoleAsync(admin, Roles.LeagueAdmin))
			{
				await userManager.AddToRoleAsync(admin, Roles.LeagueAdmin);
			}

			Console.WriteLine($"Admin account ready: {email}");
		}

		private static async Task CreateCaptainAsync(LeagueDb db, UserManager<User> userManager,
			IConfiguration config, string section)
		{
			var email = config[$"{section}:Email"];
			var password = config[$"{section}:Password"];
			var teamName = config[$"{section}:Team"];

			if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) ||
				string.IsNullOrWhiteSpace(teamName))
			{
				return;
			}

			if (await userManager.FindByEmailAsync(email) is not null)
			{
				return;  
			}

		
			var player = await db.Players
				.Where(p => p.Team.TeamName == teamName)
				.OrderBy(p => p.PlayerId)
				.FirstOrDefaultAsync();

			if (player is null)
			{
				return;   
			}

			var captain = new User
			{
				UserName = email,
				Email = email,
				EmailConfirmed = true,
				PlayerId = player.PlayerId
			};

			var result = await userManager.CreateAsync(captain, password);
			if (result.Succeeded)
			{
				await userManager.AddToRoleAsync(captain, Roles.TeamCaptain);
				await MakeAdminAsync(userManager, config["SeedCaptain1:Email"]);
			}
		}
		private static async Task MakeAdminAsync(UserManager<User> userManager, string? email)
		{
			if (string.IsNullOrWhiteSpace(email))
			{
				return;
			}

			var user = await userManager.FindByEmailAsync(email);
			if (user is not null && !await userManager.IsInRoleAsync(user, Roles.LeagueAdmin))
			{
				await userManager.AddToRoleAsync(user, Roles.LeagueAdmin);
			}
		}

		private static Team NewTeam(string name, Divisions division, Venue venue)
		{
			return new Team { TeamName = name, Division = division, Venue = venue };
		}

		private static Models.Competitions NewCompetition(string name, Shared.Enums.Competitions type, Season season, Divisions? division)
		{
			return new Models.Competitions
			{
				CompetitionName = name,
				Type = type,
				Season = season,
				Divisions = division
			};
		}

		private static void AddSamplePlayers(List<Team> teams)
		{
			string[] firstNames =
			{
			"Sean", "Mark", "Conor", "Niall", "Ciaran", "Paul",
			"Declan", "Kevin", "Barry", "Shane", "Eoin", "Darren"
			};
			string[] lastNames =
			{
			"Murphy", "Kelly", "Byrne", "Walsh", "Doyle", "Quinn",
			"Kane", "Duffy", "Reilly", "Nolan", "Brennan", "Farrell"
			};

			for (int t = 0; t < teams.Count; t++)
			{
				for (int p = 0; p < 7; p++)
				{
					teams[t].Players.Add(new Player
					{
						FirstName = firstNames[(t + p) % firstNames.Length],
						LastName = lastNames[(t * 7 + p) % lastNames.Length]
					});
				}
			}
		}

	
		private static List<Fixture> RoundRobin(Models.Competitions competition, List<Team> t)
		{
			var firstNight = DateTime.Today.AddHours(20.5);   
			var seats = new List<Team?>(t);

			if (seats.Count % 2 == 1)
			{
				seats.Add(null); 
			}

			var fixtures = new List<Fixture>();
			for (int week = 0; week < seats.Count - 1; week++)
			{
				for (int i = 0; i < seats.Count / 2; i++)
				{
					var first = seats[i];
					var second = seats[seats.Count - 1 - i];
					if (first is null || second is null)
					{
						continue;   
					}

					bool swap = week % 2 == 1;   
					fixtures.Add(new Fixture
					{
						Competition = competition,
						HomeTeam = swap ? second : first,
						AwayTeam = swap ? first : second,
						FixtureDate = firstNight.AddDays(7 * week)
					});
				}

				var last = seats[seats.Count - 1];
				seats.RemoveAt(seats.Count - 1);
				seats.Insert(1, last);
			}
			return fixtures;
		}

	}
}
