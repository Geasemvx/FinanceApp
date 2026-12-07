using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace FinanceApp.Models
{
    public class Expense
    {
        public int Id { get; set; }

        [Required]
        public string Description { get; set; } = null!;

        [Required]
        [Range(0.01, 1000000, ErrorMessage = "Amount must be positive")]
        [Precision(18, 2)]
        public decimal Amount { get; set; }

        [Required]
        public string Category { get; set; } = null!;

        public DateTime Date { get; set; } = DateTime.Now;
    }
}
