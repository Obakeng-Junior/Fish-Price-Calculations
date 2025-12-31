using FishPrices.Models;

namespace FishPrices.Controllers
{
    public class FishResult
    {
        public Fish Fish { get; set; }
        public double Quantity { get; set; }
        public double TotalPrice { get; set; }
    }
}
