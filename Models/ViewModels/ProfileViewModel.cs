using System.ComponentModel.DataAnnotations;

namespace FinTrack.Models.ViewModels
{
    public class ProfileViewModel
    {
        [Required]
        public string Currency { get; set; } = "USD";

        [Display(Name = "Monthly Income Goal")]
        [Range(0, 1000000)]
        public decimal MonthlyIncomeGoal { get; set; }

        [Display(Name = "Monthly Budget Limit")]
        [Range(0, 1000000)]
        public decimal MonthlyBudgetLimit { get; set; }
    }
}