namespace ClinicAppointmentBooking.Entities
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime AppointmentDate { get; set; }

        public AppointmentStatus AppointmentStatus { get; set; }
        //patient to many appointment
        public int PatientId { get; set; }
        public Patient Patient { get; set; }
        //doctor to many appointment
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }

        //Add 
        public WorkDay WorkDay { get; set; }

        public Shift Shift { get; set; }


    }

    public enum AppointmentStatus
    {
        Pending,
        Completed , // المريض حضر والكشف انتهى
        Cancelled
    }

}
