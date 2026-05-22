

using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
namespace ApplyingTriggers.Models.ViewModel
{
    public class StudentCreateViewModel
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public string CourseCode { get; set; } = null!;

        public IEnumerable<SelectListItem> Courses { get; set; } = Enumerable.Empty<SelectListItem>();

        public decimal CourseFee { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        
        public IFormFile Photo { get; set; } = null!;

        // property to hold uploaded photo file

        [Phone]
        public string Phone { get; set; } = string.Empty;
    }
}
