using System.ComponentModel.DataAnnotations;

namespace FinTrack.Models
{
    public enum BillingFrequency { Monthly, Annually }

    public class Subscription
    {
        public int Id { get; set; }
        
        [Required]
        public string UserId { get; set; } = string.Empty;
        
        [Required]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [Range(0.01, 100000)]
        public decimal Cost { get; set; }
        
        public BillingFrequency Frequency { get; set; } = BillingFrequency.Monthly;
        
        [DataType(DataType.Date)]
        [Display(Name = "Next Billing Date")]
        public DateTime NextBillingDate { get; set; } = DateTime.Now.AddMonths(1);
        
        public string Category { get; set; } = "Entertainment";
    }
}