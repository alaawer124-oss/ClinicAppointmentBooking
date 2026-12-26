using ClinicAppointmentBooking.Entities;
using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentBooking.Dto
{
    public class PatientResponse
    {
        [Required(ErrorMessage = "Full Name is required")]
        [MaxLength(50, ErrorMessage = "Full Name cannot exceed 50 characters")]
        [MinLength(3, ErrorMessage = "Full Name must be at least 3 characters long")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long")]
        public string Password { get; set; }
        [MaxLength(200, ErrorMessage = "Health description cannot exceed 200 characters")]
        public string descriptionofhealth { get; set; }
        [Required(ErrorMessage = "Age is required")]
        [Range(0, 100, ErrorMessage = "Age must be a valid number between 0 and 100")]
        public int Age { get; set; }
        [Required(ErrorMessage = "Gender is required")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Invalid gender value")]
        public Gender Gender { get; set; }
       
    }
}
