
using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentBooking.Dto
{
    public class UpdateAdminRequest
    {
        [Required(ErrorMessage = "Enter Full Name")]
        [MaxLength(100)]
        [MinLength(4)]
        
        public string FullName { get; set; }

        [Required(ErrorMessage = "Enter Email")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }


       
    }
}

