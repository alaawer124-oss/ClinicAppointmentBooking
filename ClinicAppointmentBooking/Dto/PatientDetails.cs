using ClinicAppointmentBooking.Entities;

namespace ClinicAppointmentBooking.Dto
{
    public class PatientDetails
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string descriptionofhealth { get; set; }
        public int Age { get; set; }
        public Gender Gender { get; set; }
        //patient to many appointment
        public ICollection<Appointment> Appointments { get; set; }
    }
   
}
