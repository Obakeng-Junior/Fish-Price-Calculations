using FishPrices.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace FishPrices.Controllers
{
    public class FishController : Controller
    {
        public IActionResult FishTable()
        {
            return View(FishList());
        }
        private List<Fish> FishList()
        {
            var fish = new List<Fish>() 
            {
                new Fish {Id = 1, ImagePath="/Images/Sardine.jpeg", FishType = "Sardines", PricePerKg = 0.29},
                new Fish {Id = 2, ImagePath="/Images/Anchovy.jpeg", FishType = "Anchovies", PricePerKg = 19.99},
                new Fish {Id = 3, ImagePath="/Images/Mackerel.jpeg", FishType = "Mackerel", PricePerKg = 46.65},
                new Fish {Id = 4, ImagePath="/Images/Hake.jpeg", FishType = "Hake", PricePerKg = 93.30},
                new Fish {Id = 5, ImagePath="/Images/Lobster.jpeg", FishType = "Lobster", PricePerKg = 533.12}
            };
            return fish.ToList();
        }
        [HttpGet]
        public IActionResult Form()
        {
            return View(FishList());
        }

        [HttpPost]
        public IActionResult CalculateTotalPrice(
        List<int> fishId,
        List<double> quantity)
        {
            var fishList = FishList();
            var selectedFish = new List<FishResult>();

            for (int i = 0; i < fishId.Count; i++)
            {
                if (quantity[i] <= 0)
                    continue;

                var fish = fishList.FirstOrDefault(f => f.Id == fishId[i]);

                if (fish != null)
                {
                    selectedFish.Add(new FishResult
                    {
                        Fish = fish,
                        Quantity = quantity[i],
                        TotalPrice = fish.PricePerKg * quantity[i]
                    });
                }
            }

            if (!selectedFish.Any())
            {
                ViewBag.ErrorMessage = "Please enter the kilogram (kg) amount for at least one fish.";
                return View("Form", fishList);
            }

          
            ViewBag.GrandTotal = selectedFish.Sum(f => f.TotalPrice);

            return View("Result", selectedFish);
        }






    }
}
