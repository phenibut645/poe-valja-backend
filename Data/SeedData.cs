using Microsoft.EntityFrameworkCore;
using poe_valja.Models;

namespace poe_valja.Data
{
    public static class SeedData
    {
        public static void Seed(ModelBuilder mb)
        {
            mb.Entity<ChainGroup>().HasData(
                new ChainGroup { Id = 1, Name = "Group A" },
                new ChainGroup { Id = 2, Name = "Group B" }
            );

            mb.Entity<Chain>().HasData(
                new Chain { Id = 1, Name = "Chain One", GroupId = 1 },
                new Chain { Id = 2, Name = "Chain Two", GroupId = 1 },
                new Chain { Id = 3, Name = "Chain Three", GroupId = 2 },
                new Chain { Id = 4, Name = "Independent", GroupId = null }
            );

            mb.Entity<Store>().HasData(
                new Store { Id = 1, Name = "Store A1", ChainId = 1, OpenTime = TimeSpan.Parse("08:00"), CloseTime = TimeSpan.Parse("17:00"), Visits = 0 },
                new Store { Id = 2, Name = "Store A2", ChainId = 1, OpenTime = TimeSpan.Parse("09:00"), CloseTime = TimeSpan.Parse("21:00"), Visits = 0 },
                new Store { Id = 3, Name = "Store B1", ChainId = 2, OpenTime = TimeSpan.Parse("00:00"), CloseTime = TimeSpan.Parse("00:00"), Visits = 0 }, // 24h
                new Store { Id = 4, Name = "Late Night", ChainId = 3, OpenTime = TimeSpan.Parse("20:00"), CloseTime = TimeSpan.Parse("03:00"), Visits = 0 }, // crosses midnight
                new Store { Id = 5, Name = "Independent Day", ChainId = 4, OpenTime = TimeSpan.Parse("10:00"), CloseTime = TimeSpan.Parse("18:00"), Visits = 0 }
            );
        }
    }
}
