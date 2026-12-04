using DundalkDartsLeague.Api.Models;
using DundalkDartsLeague.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace DundalkDartsLeague.Api.Data
{
	public class LeagueDb : IdentityDbContext<User>
	{
		public LeagueDb(DbContextOptions<LeagueDb> options) : base(options)
		{
		}

		public DbSet<Season> Seasons => Set<Season>();
		public DbSet<Divisions> Divisions => Set<Divisions>();
		public DbSet<Models.Competitions> Competitions => Set<Models.Competitions>();
		public DbSet<Player> Players => Set<Player>();
		public DbSet<Team> Teams => Set<Team>();
		public DbSet<Venue> Venues => Set<Venue>();
		public DbSet<Game> Matches => Set<Game>();
		public DbSet<Fixture> Fixtures => Set<Fixture>();

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			modelBuilder.Entity<Team>()
				.HasOne(t => t.Division)
				.WithMany(d => d.Teams)
				.HasForeignKey(t => t.DivisionId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Team>()
				.HasOne(t => t.Venue)
				.WithMany(v => v.Teams)
				.HasForeignKey(t => t.VenueId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Models.Competitions>()
				.HasOne(c => c.Season)
				.WithMany(s => s.Competitions)
				.HasForeignKey(c => c.SeasonId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Fixture>()
				.HasOne(f => f.Competition)
				.WithMany(c => c.Fixtures)
				.HasForeignKey(f => f.CompetitionId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Game>()
				.HasOne(g => g.Fixture)
				.WithMany(f => f.Games)
				.HasForeignKey(g => g.FixtureId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<Fixture>()
				.HasOne(f => f.HomeTeam)
				.WithMany()
				.HasForeignKey(f => f.HomeTeamId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Fixture>()
				.HasOne(f => f.AwayTeam)
				.WithMany()
				.HasForeignKey(f => f.AwayTeamId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Fixture>()
				.HasOne(f => f.HomeMotm)
				.WithMany()
				.HasForeignKey(f => f.HomeMotmId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Fixture>()
				.HasOne(f => f.AwayMotm)
				.WithMany()
				.HasForeignKey(f => f.AwayMotmId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Game>()
				.HasOne(g => g.HomePlayer)
				.WithMany()
				.HasForeignKey(g => g.HomePlayerId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Game>()
				.HasOne(g => g.AwayPlayer)
				.WithMany()
				.HasForeignKey(g => g.AwayPlayerId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Fixture>()
				.Property(f => f.status)
				.HasConversion<string>()
				.HasMaxLength(30);

			modelBuilder.Entity<Models.Competitions>()
				.Property(c => c.Type)
				.HasConversion<string>()
				.HasMaxLength(30);

			modelBuilder.Entity<Team>()
				.HasIndex(t => t.TeamName)
				.IsUnique();
		}
	}
}
