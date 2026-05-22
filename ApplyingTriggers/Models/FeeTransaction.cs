using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApplyingTriggers.Models
{
    public class FeeTransaction
    {
        [Key]
        public int TransactionId { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }

        [Column(TypeName = "date")]
        public DateTime TransactionDate { get; set; }
        public string PaymentMode { get; set; } = string.Empty; // e.g. Credit card
        [Column(TypeName = "decimal(8,2)")]
        public decimal PaymentAmount { get; set; }
        [ValidateNever]
        public Students Student { get; set; } = null!; //navigation

    }
}
