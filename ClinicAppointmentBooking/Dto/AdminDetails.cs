using ClinicAppointmentBooking.Entities;

namespace ClinicAppointmentBooking.Dto
{
    public class AdminDetails
    {
        public string FullName { get; set; }
        public string Email { get; set; }
      
        public ICollection<Specialty> Specialties { get; set; }
    }
}
