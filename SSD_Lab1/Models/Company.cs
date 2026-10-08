using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SSD_Lab1.Models
{
    /// <summary>
    /// Company entity representing enterprise records.
    /// Per requirements:
    /// - Mandatory fields: Id, Name, YearsInBusiness, Website.
    /// - Optional field: Province.
    /// - Includes suitable annotations for display and validation purposes.
    /// </summary>
    public class Company
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Company ID")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Company name is required.")]
        [Display(Name = "Company Name")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Company name must be between 2 and 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Years in business is required.")]
        [Display(Name = "Years in Business")]
        [Range(0, 500, ErrorMessage = "Years in business must be a non-negative number up to 500.")]
        public int? YearsInBusiness { get; set; }

        [Required(ErrorMessage = "Website URL is required.")]
        [Display(Name = "Website URL")]
        [Url(ErrorMessage = "Please enter a valid website URL (e.g. https://www.example.com).")]
        [StringLength(255, ErrorMessage = "Website URL cannot exceed 255 characters.")]
        public string Website { get; set; } = string.Empty;

        [Display(Name = "Province / Region")]
        [StringLength(50, ErrorMessage = "Province cannot exceed 50 characters.")]
        public string? Province { get; set; }
    }
}