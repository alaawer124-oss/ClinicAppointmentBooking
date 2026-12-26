using ClinicAppointmentBooking.Entities;
using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentBooking.Dto
{
    public class DoctorResponse
    {
        [Required(ErrorMessage = "Enter FullName")]
        [MaxLength(100, ErrorMessage = "FullName cannot exceed 100 characters")]
        [MinLength(4, ErrorMessage = "FullName must be at least 4 characters long")]
        public string FullName { get; set; }
        [Required(ErrorMessage = ("Enter Email"))]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        
        public string Email { get; set; }
        [Required(ErrorMessage = "Enter Password")]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; }

      
        public string Specialization { get; set; }
        [Required(ErrorMessage = ("Enter PhoneNumber"))]
        public string PhoneNumber { get; set; }

        public string Description { get; set; }

        [Required]
        [Range(1, 8, ErrorMessage = "Specialty ID must be between 1 and 8.")]
        public int SpecialtyId { get; set; }

        [Required]
        [Range(1, 2, ErrorMessage = "Invalid Shift")]
        public Shift Shift { get; set; }
        [Required]
        [MinLength(1, ErrorMessage = "Select at least one work day")]
        public List<WorkDay> WorkDays { get; set; } = new();
      


    }
   
}
