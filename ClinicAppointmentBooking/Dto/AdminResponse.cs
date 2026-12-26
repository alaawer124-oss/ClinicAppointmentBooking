using ClinicAppointmentBooking.Entities;
using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentBooking.Dto
{
    public class AdminResponse
    {
        [Required(ErrorMessage = "Enter Full Name")]
        [MaxLength(100, ErrorMessage = "Full Name cannot exceed 100 characters")]
        [MinLength(4, ErrorMessage = "Full Name must be at least 4 characters long")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Enter Email")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Enter Password")]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Select at least one specialty")]
        [MinLength(1, ErrorMessage = "Select at least one specialty")]
        public List<int> SpecialtyIds { get; set; } = new();
    }
}
