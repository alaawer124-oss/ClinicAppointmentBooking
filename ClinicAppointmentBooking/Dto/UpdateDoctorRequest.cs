using ClinicAppointmentBooking.Entities;
using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentBooking.Dto
{
    public class UpdateDoctorRequest
    {
        [Required(ErrorMessage = "Enter FullName")]
        [MaxLength(100)]
        [MinLength(4)]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Enter Email")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Enter PhoneNumber")]
        public string PhoneNumber { get; set; }

        public string Description { get; set; }
        [Required]
        [Range(1, 2, ErrorMessage = "Invalid Shift")]
        public Shift Shift { get; set; }
        [Required]
        [MinLength(1, ErrorMessage = "Select at least one work day")]
        public List<WorkDay> WorkDays { get; set; } = new();
    }
}
