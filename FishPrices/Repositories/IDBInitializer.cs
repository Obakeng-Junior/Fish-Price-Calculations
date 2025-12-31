using FishPrices.Controllers.Data;

namespace FishPrices.Repositories
{
    public interface IDBInitializer
    {
        void Initialize(FishDbContext context);
    }
}
