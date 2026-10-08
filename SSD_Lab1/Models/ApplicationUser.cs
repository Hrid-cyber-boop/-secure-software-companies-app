using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace SSD_Lab1.Models
{
    /// <summary>
    /// ApplicationUser extends IdentityUser with custom profile fields per lab requirements:
    /// - Required fields: FirstName, LastName, UserName, Email.
    /// - Optional fields: PhoneNumber, City.
    /// - NOTE: UserName, Email, and PhoneNumber are inherited from IdentityUser and are NOT
    ///   re-declared here to avoid duplicate properties and EF mapping conflicts.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        [PersonalData]
        [Required(ErrorMessage = "First name is mandatory.")]
        [Display(Name = "First Name")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
        public string FirstName { get; set; } = string.Empty;

        [PersonalData]
        [Required(ErrorMessage = "Last name is mandatory.")]
        [Display(Name = "Last Name")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters.")]
        public string LastName { get; set; } = string.Empty;

        [PersonalData]
        [Display(Name = "City")]
        [StringLength(50, ErrorMessage = "City cannot exceed 50 characters.")]
        public string? City { get; set; }
    }
}