using FishPrices.Models;
using Microsoft.EntityFrameworkCore;

namespace FishPrices.Controllers.Data
{
    public class FishDbContext : DbContext
    {
 
        public FishDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Fish> Fishes { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Fish>().ToTable("Student");
        }
    }
}


