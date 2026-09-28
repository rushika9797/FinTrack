namespace FinTrack.Models.ViewModels
{
    public class DashboardViewModel
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetSavings => TotalIncome - TotalExpenses;
        public decimal TotalSubscriptionMonthlyCost { get; set; }
        public decimal TotalSubscriptionYearlyCost { get; set; }
        public decimal MonthlyBudgetLimit { get; set; }
        public string Currency { get; set; } = "USD";
        
        public List<Subscription> UpcomingRenewals { get; set; } = new();
        public Dictionary<string, decimal> CategoryBreakdown { get; set; } = new();
    }
}