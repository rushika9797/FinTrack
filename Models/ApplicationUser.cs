using Microsoft.AspNetCore.Identity;

namespace FinTrack.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Currency { get; set; } = "USD";
        public decimal MonthlyIncomeGoal { get; set; } = 0;
        public decimal MonthlyBudgetLimit { get; set; } = 0;
    }
}