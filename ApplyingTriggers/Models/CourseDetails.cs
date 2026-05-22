using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApplyingTriggers.Models
{
    public class CourseDetails
    {
        [Key]
        [Required]
        [StringLength(8, MinimumLength = 8,
    ErrorMessage = "Course code must be 8 characters long")]
        public string CourseCode { get; set; } = null!;
        public string CourseName { get; set; } = string.Empty;
        [Column(TypeName = "decimal(6,2)")] //maximum value is 9999.99

        public decimal Price { get; set; }
        public int DurationInWeeks { get; set; }
        [ValidateNever]
        public List<Students>? Students { get; set; } = null!;//navigation property

    }
}
