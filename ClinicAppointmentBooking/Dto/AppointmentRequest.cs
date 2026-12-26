using ClinicAppointmentBooking.Entities;
using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentBooking.Dto
{
    public class AppointmentRequest
    {
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public WorkDay WorkDay { get; set; }
    }
}
