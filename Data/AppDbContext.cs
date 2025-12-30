using Microsoft.EntityFrameworkCore;

using Scorer.Model;

namespace Scorer.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Player> Player { get; set; }
        public DbSet<Team> Team { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<Match> Match { get; set; }
        public DbSet<PlayerScore> PlayerScore { get; set; }
        public DbSet<Tournament> Tournament { get; set; }
        public DbSet<Admin> Admins { get; set; }
    }
}
