using FishPrices.Controllers.Data;
using FishPrices.Models;

namespace FishPrices.Repositories
{
    public class DBInitializerRepo : IDBInitializer
    {
        public void Initialize(FishDbContext context)
        {
            context.Database.EnsureCreated();
            if (context.Fishes.Any())
            {
                return; // DB has been seeded
            }
            var fishes = new Fish[]
            {
                new Fish {Id = 1, FishType = "Sardines", PricePerKg = 0.29},
                new Fish {Id = 2, FishType = "Anchovies", PricePerKg = 19.99},
                new Fish {Id = 3, FishType = "Mackerel", PricePerKg = 46.65},
                new Fish {Id = 4, FishType = "Hake", PricePerKg = 93.30},
                new Fish {Id = 5, FishType = "Lobster", PricePerKg = 533.12}
            };
            foreach (Fish f in fishes)
            {
                context.Fishes.Add(f);
            }
            context.SaveChanges();
        }
    }
}
