namespace ClinicAppointmentBooking.Entities
{
    public class Specialty
    {
        public int SpecialtyId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        //Specialty to many Doctor
        public ICollection<Doctor> Doctors { get; set; }
        public int? AdminId { get; set; }

        public Admin? Admin { get; set; }
    }
}
