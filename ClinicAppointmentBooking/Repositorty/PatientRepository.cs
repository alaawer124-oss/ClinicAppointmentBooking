using ClinicAppointmentBooking.AppDbContext;
using ClinicAppointmentBooking.Dto;
using ClinicAppointmentBooking.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;


namespace ClinicAppointmentBooking.Repositorty
{
    public class PatientRepository : IPatientRepository

    {
        private readonly AppointmentDbContect _context;
        private readonly IPasswordHasher<Patient> _patientHasher;
        public PatientRepository(AppointmentDbContect context, IPasswordHasher<Patient> patientHasher)
        {
            _context = context;
            _patientHasher = patientHasher;
        }


        public async Task<Patient> GetByIdAsync(int id)
        {
            return await _context.Patients.FindAsync(id);
           
        }
        public async Task<Patient?> CheckEmailAsync(string email)
        {

            return await _context.Patients.FirstOrDefaultAsync(p => p.Email == email);
        }

        public async Task<int> AddAsync(PatientResponse patient)
        {
          var newPatient = new Patient
          {
            FullName = patient.FullName,
            Email = patient.Email,
              // Convert Password to Hash
              PasswordHash = _patientHasher.HashPassword(
            null!,
            patient.Password
        ),
              descriptionofhealth = patient.descriptionofhealth,
            Age = patient.Age,
            Gender = patient.Gender
          };
            await _context.Patients.AddAsync(newPatient);
            await _context.SaveChangesAsync();
            return newPatient.PatientId;
        }

        public async Task<int> UpdateAsync(int id, UpdatePatientRequest updatePatient)
        {
            var existingPatient = await _context.Patients.FindAsync(id);
            if (existingPatient != null)
            {
                existingPatient.FullName = updatePatient.FullName;
                existingPatient.Email = updatePatient.Email;
                existingPatient.descriptionofhealth = updatePatient.descriptionofhealth;
                existingPatient.Age = updatePatient.Age;
                existingPatient.Gender = updatePatient.Gender;
                await _context.SaveChangesAsync();
            }
            return existingPatient.PatientId;
        }
        public async Task DeleteAsync(int id)
        {
            var existingPatient = await _context.Patients.FindAsync(id);
            if (existingPatient != null)
            {
                _context.Patients.Remove(existingPatient);
                await _context.SaveChangesAsync();
            }
        }


        public async Task<PatientDetails> GetDetailAsync(int id)
        {
            var patient = await _context.Patients.Include(p => p.Appointments)
        .FirstAsync(p => p.PatientId == id);

            var patientDetails = new PatientDetails
            {
                FullName = patient.FullName,
                Email = patient.Email,
                descriptionofhealth = patient.descriptionofhealth,
                Age = patient.Age,
                Gender = patient.Gender,
                Appointments = patient.Appointments
            };

            return patientDetails;
        }


        public async Task<List<Specialty>> GetSpecialtiesAsync()
        {
            return await _context.Specialties
                .Select(s => new Specialty
                {
                    SpecialtyId = s.SpecialtyId,
                    Name = s.Name
                })
                .ToListAsync();
        }
        public async Task<List<DoctorForPatient>> GetDoctorsBySpecialtyAsync(int specialtyId)
        {
            var doctors = await _context.Doctors
         .Where(d => d.SpecialtyId == specialtyId)
         .ToListAsync();

            var result = new List<DoctorForPatient>();

            foreach (var doctor in doctors)
            {
                int count = await _context.Appointments.CountAsync(a =>
                    a.DoctorId == doctor.DoctorId &&
                    a.AppointmentDate.Date == DateTime.Today &&
                    a.AppointmentStatus != AppointmentStatus.Cancelled);

                if (count >= 30)
                    continue;

                result.Add(new DoctorForPatient
                {
                    DoctorId = doctor.DoctorId,
                    FullName = doctor.FullName,
                    Description = doctor.Description,
                    Shift = doctor.Shift,
                    WorkDays = doctor.WorkDays,
                    BookedPatients = count,
                    AvailablePatients = 30 - count
                });
            }

            return result;


        }

        public async Task<bool> AddAppointmentBooking(AppointmentRequest request)
        {
            var doctor = await _context.Doctors.FindAsync(request.DoctorId);

            if (doctor == null)
                return false;

            // Check work day
            if (!doctor.WorkDays.Contains(request.WorkDay))
                return false;

            // Count patients
            int count = await _context.Appointments.CountAsync(a =>
                a.DoctorId == request.DoctorId &&
                a.AppointmentStatus != AppointmentStatus.Cancelled &&
                a.CreatedAt.Date == DateTime.Today);

            if (count >= 30)
                return false;

            var newBooking = new Appointment
            {
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                AppointmentStatus = AppointmentStatus.Pending,
                CreatedAt = DateTime.Now
            };

            await _context.Appointments.AddAsync(newBooking);
            await _context.SaveChangesAsync();

            return true;
        }

    }

       
    
}
