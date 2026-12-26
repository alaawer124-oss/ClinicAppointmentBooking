using ClinicAppointmentBooking.Entities;
using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentBooking.Dto
{
    public class SpecialtyResponse
    {
        [Required(ErrorMessage = "Specialty Name is required")]
        [MaxLength(100, ErrorMessage = "Specialty Name cannot exceed 100 characters")]
        [MinLength(2, ErrorMessage = "Specialty Name must be at least 2 characters long")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Specialty Description is required")]
        public string Description { get; set; }
       
    }
}