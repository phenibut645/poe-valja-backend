using Microsoft.EntityFrameworkCore;
using poe_valja.Models;

namespace poe_valja.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Store> Stores => Set<Store>();
        public DbSet<Chain> Chains => Set<Chain>();
        public DbSet<ChainGroup> ChainGroups => Set<ChainGroup>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            SeedData.Seed(modelBuilder);
        }
    }
}
