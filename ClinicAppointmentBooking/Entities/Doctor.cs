using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentBooking.Entities
{
    public class Doctor
    {
        public int DoctorId { get; set; }
        public string FullName { get; set; }
      
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Specialization { get; set; }
        public string PhoneNumber { get; set; }
        public string Description { get; set; }
        //Admin add Doctor status to approve or reject the doctor
        public string status { get; set; }

        //update time toAppointmentBooking
        public Shift Shift { get; set; }

        public List<WorkDay> WorkDays { get; set; } = new();
        //Specialty to many Doctor
        public int SpecialtyId { get; set; }
        public Specialty Specialty { get; set; }
        //doctor to many appointment
        public ICollection<Appointment> Appointments { get; set; }
        //

      

    }
    //
    public enum Shift
    {
        Morning = 1,
        Evening = 2
    }
    public enum WorkDay
    {
        Saturday = 1,
        Sunday = 2,
        Monday = 3,
        Tuesday = 4,
        Wednesday = 5,
        Thursday = 6,
        Friday = 7
    }

}
