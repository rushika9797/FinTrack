// using FinTrack.Data;
// using FinTrack.Models;
// using FinTrack.Models.ViewModels;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Identity;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using System.Security.Claims;

// namespace FinTrack.Controllers
// {
//     [Authorize]
//     public class DashboardController : Controller
//     {
//         private readonly ApplicationDbContext _context;
//         private readonly UserManager<ApplicationUser> _userManager;

//         public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
//         {
//             _context = context;
//             _userManager = userManager;
//         }

//         public async Task<IActionResult> Index()
//         {
//             var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
//             var user = await _userManager.FindByIdAsync(userId);

//             var now = DateTime.Now;
//             var startOfMonth = new DateTime(now.Year, now.Month, 1);

//             var transactions = await _context.Transactions
//                 .Include(t => t.Category)
//                 .Where(t => t.UserId == userId && t.Date >= startOfMonth)
//                 .ToListAsync();

//             var subscriptions = await _context.Subscriptions
//                 .Where(s => s.UserId == userId)
//                 .ToListAsync();

//             // Renewal Alerts (next 7 days)
//             var upcomingRenewals = subscriptions
//                 .Where(s => s.NextBillingDate >= now.Date && s.NextBillingDate <= now.Date.AddDays(7))
//                 .OrderBy(s => s.NextBillingDate)
//                 .ToList();

//             // Category breakdown for expenses
//             var categoryBreakdown = transactions
//                 .Where(t => !t.IsIncome)
//                 .GroupBy(t => t.Category?.Name ?? "Uncategorized")
//                 .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));

//             // Cost projections
//             var monthlySubCost = subscriptions.Sum(s => 
//                 s.Frequency == BillingFrequency.Monthly ? s.Cost : s.Cost / 12);
//             var yearlySubCost = subscriptions.Sum(s => 
//                 s.Frequency == BillingFrequency.Annually ? s.Cost : s.Cost * 12);

//             var viewModel = new DashboardViewModel
//             {
//                 TotalIncome = transactions.Where(t => t.IsIncome).Sum(t => t.Amount),
//                 TotalExpenses = transactions.Where(t => !t.IsIncome).Sum(t => t.Amount),
//                 TotalSubscriptionMonthlyCost = monthlySubCost,
//                 TotalSubscriptionYearlyCost = yearlySubCost,
//                 MonthlyBudgetLimit = user?.MonthlyBudgetLimit ?? 0,
//                 Currency = user?.Currency ?? "USD",
//                 UpcomingRenewals = upcomingRenewals,
//                 CategoryBreakdown = categoryBreakdown
//             };

//             return View(viewModel);
//         }
//     }
// }

using System.Security.Claims;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);

            var transactions = await _context.Transactions
                .Include(t => t.Category)
                .Where(t => t.UserId == userId)
                .ToListAsync();

            var subscriptions = await _context.Subscriptions
                .Where(s => s.UserId == userId)
                .ToListAsync();

            decimal totalIncome = transactions.Where(t => t.IsIncome).Sum(t => t.Amount);
            decimal totalExpenses = transactions.Where(t => !t.IsIncome).Sum(t => t.Amount);
            decimal totalSubsCost = subscriptions.Sum(s => s.Cost);

            // Group expenses by category for pie chart
            var categoryBreakdown = transactions
                .Where(t => !t.IsIncome && t.Category != null)
                .GroupBy(t => t.Category!.Name)
                .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));

            var model = new DashboardViewModel
            {
                TotalIncome = totalIncome,
                TotalExpenses = totalExpenses,
                TotalSubscriptionMonthlyCost = totalSubsCost,
                MonthlyBudgetLimit = user?.MonthlyBudgetLimit ?? 0,
                Currency = "USD",
                CategoryBreakdown = categoryBreakdown,
                UpcomingRenewals = subscriptions
                    .Where(s => s.NextBillingDate >= DateTime.Now && s.NextBillingDate <= DateTime.Now.AddDays(7))
                    .OrderBy(s => s.NextBillingDate)
                    .ToList()
            };

            return View(model);
        }
    }
}