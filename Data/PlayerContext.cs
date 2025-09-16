using Microsoft.EntityFrameworkCore;
using Assignments_11._3.Model;
namespace Assignments_11._3.Data
{
    public class PlayerContext : DbContext
    {
        public PlayerContext(DbContextOptions<PlayerContext> options) : base(options)
        {
        }
        public DbSet<LiverpoolPlayer> LiverpoolPlayers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LiverpoolPlayer>().HasData(
                new LiverpoolPlayer { Id = 1, Name = "Virgil Van Dijk", Position = "Defender", JerseyNumber = 4, Age = 30, Nationality = "Netherlands"},
                new LiverpoolPlayer { Id = 2, Name = "Alisson Becker", Position = "Goalkeeper", JerseyNumber = 1, Age = 31, Nationality = "Brazil"},
                new LiverpoolPlayer { Id = 3, Name = "Mohamed Salah", Position = "Forward", JerseyNumber = 11, Age = 31, Nationality = "Egypt"},
                new LiverpoolPlayer { Id = 4, Name = "Sadio Mane", Position = "Forward", JerseyNumber = 10, Age = 30, Nationality = "Senegal"},
                new LiverpoolPlayer { Id = 5, Name = "Trent Alexander-Arnold", Position = "Defender", JerseyNumber = 66, Age = 25, Nationality = "England" }
            );
        }
    }
}
