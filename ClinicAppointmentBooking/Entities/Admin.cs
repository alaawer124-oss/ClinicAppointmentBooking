namespace ClinicAppointmentBooking.Entities
{
    public class Admin
    {
        public int AdminId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        //Admin to many Specialty
        public ICollection<Specialty> Specialties { get; set; }
      

    }
}
