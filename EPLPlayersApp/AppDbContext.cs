using Microsoft.EntityFrameworkCore;
using EPLPlayersApp.Tables; 
namespace EPLPlayersApp
{
    public class AppDbContext : DbContext // Контекст бази даних
    {
        public DbSet<Player> Players { get; set; } // Таблиця гравців
        public DbSet<Club> Clubs { get; set; } // Таблиця клубів
        public DbSet<Position> Positions { get; set; } // Таблиця позицій

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=EPLPlayers.db"); // Налаштування підключення до SQLite бази даних
        }
    }
}