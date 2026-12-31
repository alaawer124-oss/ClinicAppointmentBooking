using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentBooking.Dto
{
    public class loginrequest
    {
        [Required(ErrorMessage = ("Enter Email"))]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Enter Password")]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; }
    }
}
