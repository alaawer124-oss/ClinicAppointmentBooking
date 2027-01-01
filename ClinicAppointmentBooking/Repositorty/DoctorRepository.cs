using ClinicAppointmentBooking.AppDbContext;
using ClinicAppointmentBooking.Dto;
using ClinicAppointmentBooking.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace ClinicAppointmentBooking.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        //
        private readonly AppointmentDbContect _context;
        private readonly IPasswordHasher<Doctor> _doctorHasher;
        public DoctorRepository(AppointmentDbContect context, IPasswordHasher<Doctor> doctorHasher)
        {
            _context = context;
            _doctorHasher = doctorHasher;
        }
        public async Task<Doctor?> CheckEmailAsync(String email)
        {
            return await _context.Doctors.FirstOrDefaultAsync(d => d.Email == email);
        }
        [HttpPost]
        public async Task<int> AddAsync(DoctorResponse doctorRes)
        {
            // Check if Specialty exists
            var specialty = await _context.Specialties
                .FindAsync(doctorRes.SpecialtyId);
            //ل ده حماية إضافية حتى لو حصل حذف أو تغيير في بيانات التخصصات مستقبلًا
            if (specialty == null)
                return 0;

            // Convert DTO to Entity
            var newDoctor = new Doctor
            {
                FullName = doctorRes.FullName,
                Email = doctorRes.Email,
                // Convert Password to Hash
                PasswordHash = _doctorHasher.HashPassword(
                    null!,
                    doctorRes.Password
                ),

                // Automatically get specialization from Specialty table
                Specialization = specialty.Name,

                PhoneNumber = doctorRes.PhoneNumber,
                Description = doctorRes.Description,
                SpecialtyId = specialty.SpecialtyId,
                Shift = doctorRes.Shift,
                WorkDays = doctorRes.WorkDays,
                status = "Pending"
            };

            _context.Doctors.Add(newDoctor);

            await _context.SaveChangesAsync();

            return newDoctor.DoctorId;
        }
        public async Task<Doctor> GetByIdAsync(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            return doctor;
        }
        public async Task <DoctorDetails> GetDetailAsync(int id) {
            var doctor = await _context.Doctors
                     .Include(d => d.Specialty)
                     .Include(d => d.Appointments)
                     .FirstOrDefaultAsync(d => d.DoctorId == id);
            var doctorDetails = new DoctorDetails
            {
                FullName = doctor.FullName,
                Email = doctor.Email,
                Specialization = doctor.Specialization,
                PhoneNumber = doctor.PhoneNumber,
                Description = doctor.Description,
                status = doctor.status,
                Shift = doctor.Shift,
              WorkDays = doctor.WorkDays
            };

            return doctorDetails;
        }
        public async Task<int> UpdateAsync(int id, UpdateDoctorRequest updatedoctor)
        {
            var doctorUpdate = await _context.Doctors.FindAsync(id);
            if (doctorUpdate != null )
            {
                doctorUpdate.FullName = updatedoctor.FullName;
                doctorUpdate.Email = updatedoctor.Email;
                doctorUpdate.PhoneNumber = updatedoctor.PhoneNumber;
                doctorUpdate.Description = updatedoctor.Description;
                doctorUpdate.Shift = updatedoctor.Shift;
                doctorUpdate.WorkDays = updatedoctor.WorkDays;
                await _context.SaveChangesAsync();
            }
            return id;

        }
        public async Task DeleteAsync(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Appointment>> GetAppointmentsAsync(int id)
        {
            var appointments = await _context.Appointments.Where(a => a.DoctorId == id).ToListAsync();
            return appointments;
        }

        public async Task<List<Doctor>> GetAllDoctorsAsync(int specialtyId)
        {
            var doctors = await _context.Doctors
                .GroupBy(d => d.SpecialtyId)
                .Where(g => g.Key == specialtyId)
                .SelectMany(g => g)
                .ToListAsync();
            //مهم: SelectMany هنا بترجع الدكاترة نفسهم، مش الـ Groups.

            return doctors;
        }

       

        
    }
}
