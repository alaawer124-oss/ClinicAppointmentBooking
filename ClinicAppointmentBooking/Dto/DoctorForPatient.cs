using ClinicAppointmentBooking.Entities;

namespace ClinicAppointmentBooking.Dto
{
    public class DoctorForPatient
    {
        public int DoctorId { get; set; }
        public string FullName { get; set; }
        public string Description { get; set; }
        public Shift Shift { get; set; }
        public List<WorkDay> WorkDays { get; set; }
        public int BookedPatients { get; set; }
        public int AvailablePatients { get; set; }
    }
}
