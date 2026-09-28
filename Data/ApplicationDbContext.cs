using FinTrack.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Salary", IconClass = "bi-cash-stack", IsIncome = true },
                new Category { Id = 2, Name = "Food & Dining", IconClass = "bi-cup-hot", IsIncome = false },
                new Category { Id = 3, Name = "Rent & Utilities", IconClass = "bi-house-door", IsIncome = false },
                new Category { Id = 4, Name = "Entertainment", IconClass = "bi-controller", IsIncome = false },
                new Category { Id = 5, Name = "Health & Gym", IconClass = "bi-heart-pulse", IsIncome = false },
                new Category { Id = 6, Name = "Investments", IconClass = "bi-graph-up-arrow", IsIncome = true }
            );
        }
    }
}