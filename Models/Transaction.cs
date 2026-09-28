using System.ComponentModel.DataAnnotations;

namespace FinTrack.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        
        [Required]
        public string UserId { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [Range(0.01, 1000000)]
        public decimal Amount { get; set; }
        
        public bool IsIncome { get; set; }
        
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Now;
        
        [Display(Name = "Category")]
        public int CategoryId { get; set; }
        
        public Category? Category { get; set; }
    }
}