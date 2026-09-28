using System.ComponentModel.DataAnnotations;

namespace FinTrack.Models
{
    public class Category
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; } = string.Empty;
        
        public string IconClass { get; set; } = "bi-tag";
        
        public bool IsIncome { get; set; } = false;
    }
}