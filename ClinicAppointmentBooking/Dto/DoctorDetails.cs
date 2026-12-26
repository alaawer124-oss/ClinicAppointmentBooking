using ClinicAppointmentBooking.Entities;

namespace ClinicAppointmentBooking.Dto
{
    public class DoctorDetails
    {
        public string FullName { get; set; }

        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Specialization { get; set; }
        public string PhoneNumber { get; set; }
        public string Description { get; set; }
        public string status { get; set; }
        public Shift Shift { get; set; }

        public List<WorkDay> WorkDays { get; set; } = new();
        public Specialty Specialty { get; set; }
       
        public ICollection<Appointment> Appointments { get; set; }
    }
}
