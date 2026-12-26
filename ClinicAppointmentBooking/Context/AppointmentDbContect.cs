using ClinicAppointmentBooking.Controllers;
using ClinicAppointmentBooking.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointmentBooking.AppDbContext
{
    public class AppointmentDbContect : DbContext
    {
        private readonly IConfiguration _configuration;
       public AppointmentDbContect(DbContextOptions<AppointmentDbContect> options, IConfiguration configuration)
            : base(options)
        {
           _configuration = configuration;
        }

        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Specialty> Specialties { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
           

            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Missing or empty DefaultConnection connection string.");
            }

            optionsBuilder.UseSqlServer(connectionString).EnableSensitiveDataLogging().LogTo(Console.WriteLine);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure the relationships between entities
            modelBuilder.Entity<Doctor>()
                .HasMany(d => d.Appointments)
                .WithOne(a => a.Doctor)
                .HasForeignKey(a => a.DoctorId);
            modelBuilder.Entity<Patient>()
                .HasMany(p => p.Appointments)
                .WithOne(a => a.Patient)
                .HasForeignKey(a => a.PatientId);
            modelBuilder.Entity<Specialty>()
                .HasMany(s => s.Doctors)
                .WithOne(d => d.Specialty)
                .HasForeignKey(d => d.SpecialtyId);
            
            //Unique
            modelBuilder.Entity<Doctor>()
                .HasIndex(d => d.Email)
                .IsUnique();
            modelBuilder.Entity<Admin>()
                .HasIndex(a => a.Email)
                .IsUnique();
            modelBuilder.Entity<Admin>()
                .HasMany(a => a.Specialties)
                .WithOne(s => s.Admin)
                .HasForeignKey(s => s.AdminId);

            //Add Specialty  Add migration
            modelBuilder.Entity<Specialty>().HasData(
                new Specialty
                {
                    SpecialtyId = 1,
                    Name = "Cardiology",
                    Description = "Heart and blood vessel diseases"
                },
                new Specialty
                {
                    SpecialtyId = 2,
                    Name = "Dermatology",
                    Description = "Skin, hair and nail diseases"
                },
                new Specialty
                {
                    SpecialtyId = 3,
                    Name = "Dentistry",
                    Description = "Teeth and oral health"
                },
                new Specialty
                {
                    SpecialtyId = 4,
                    Name = "Pediatrics",
                    Description = "Medical care for children"
                },
                new Specialty
                {
                    SpecialtyId = 5,
                    Name = "Neurology",
                    Description = "Brain and nervous system diseases"
                },
                new Specialty
                {
                    SpecialtyId = 6,
                    Name = "Orthopedics",
                    Description = "Bones, joints and muscles"
                },
                new Specialty
                {
                    SpecialtyId = 7,
                    Name = "Ophthalmology",
                    Description = "Eye diseases and vision care"
                },
                new Specialty
                {
                    SpecialtyId = 8,
                    Name = "Psychiatry",
                    Description = "Mental health care"
                }
            );





        }
    }
}

