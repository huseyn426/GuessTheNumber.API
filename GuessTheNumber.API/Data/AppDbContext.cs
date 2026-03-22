using GuessTheNumber.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GuessTheNumber.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }

        public DbSet<Score> Scores { get; set; }
    }
}
