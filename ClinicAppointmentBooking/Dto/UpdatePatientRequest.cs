using ClinicAppointmentBooking.Entities;
using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentBooking.Dto
{
    public class UpdatePatientRequest
    {
        [Required(ErrorMessage = "Enter FullName")]
        [MaxLength(100)]
        [MinLength(4)]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Enter Email")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Enter Health Description")]
        public string descriptionofhealth { get; set; }

        [Range(1, 120, ErrorMessage = "Age must be between 1 and 120")]
        public int Age { get; set; }

        [Required]
        [EnumDataType(typeof(Gender))]
        public Gender Gender { get; set; }
    }
}
