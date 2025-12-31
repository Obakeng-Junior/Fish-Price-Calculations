using System.ComponentModel.DataAnnotations;

namespace FishPrices.Models
{
    public class Fish
    {
        [Key]
        public int Id { get; set; }
        public string ImagePath { get; set; }

        [Display(Name = "Fish Type")]
        public String FishType { get; set; }

        [DisplayFormat(DataFormatString = "R{0:F2}")]
        [Display(Name = "Fish Price per kg")]
        public double PricePerKg { get; set; }

        [Display(Name = "Enter the Total Kg")]
        public double KgOfFish { get; set; }

        [Display(Name = "Select Fish Types")]
        public bool IsChecked { get; set; }
    }
}
