using Microsoft.AspNetCore.Mvc;

namespace FishPrices.Controllers
{
    public class CalculateTotalPriceController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
