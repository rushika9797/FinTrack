using Microsoft.AspNetCore.Identity;

namespace FinTrack.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Currency { get; set; } = "USD";
        public decimal MonthlyIncomeGoal { get; set; }
        public decimal MonthlySavingsGoal { get; set; }
    }
}