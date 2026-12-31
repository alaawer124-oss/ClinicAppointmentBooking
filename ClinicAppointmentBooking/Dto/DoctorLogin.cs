using System.ComponentModel.DataAnnotations;
using System.Transactions;

namespace ClinicAppointmentBooking.Dto
{
    public class DoctorLogin
    {
        [Required (ErrorMessage="Enter an email")]
        [EmailAddress (ErrorMessage = "Invalid email format")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Enter a password")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; }
    }
}
