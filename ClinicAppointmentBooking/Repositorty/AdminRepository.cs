using ClinicAppointmentBooking.AppDbContext;
using ClinicAppointmentBooking.Dto;
using ClinicAppointmentBooking.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointmentBooking.Repositorty
{
    public class AdminRepository : IAdminRepository
    {
        private readonly AppointmentDbContect _context;
        public AdminRepository(AppointmentDbContect context)
        {
            _context = context;
        }

        public async Task<Admin?> CheckEmail(AdminResponse adminRes)
        {
            return await _context.Admins
                .FirstOrDefaultAsync(a => a.Email == adminRes.Email);
        }
        public async Task<Admin?> CheckEmailUp(UpdateAdminRequest updateadmin)
        {
            return await _context.Admins.FirstOrDefaultAsync(a => a.Email == updateadmin.Email);
        }
        public async Task<Admin?> GetByIdAsync(int id)
        {
            return await _context.Admins
                .FirstOrDefaultAsync(a => a.AdminId == id);
        }

        public async Task<int> AddAsync(AdminResponse adminRes)
        {
            // Convert AdminDTO to Admin entity
            var newAdmin = new Admin
            {
                FullName = adminRes.FullName,
                Email = adminRes.Email,
                PasswordHash = adminRes.Password ,
                Specialties = (ICollection<Specialty>)adminRes.SpecialtyIds
                
            };
            await _context.Admins.AddAsync(newAdmin);
            await _context.SaveChangesAsync();
            return newAdmin.AdminId;

        }


        public async Task<AdminDetails> GetDetailAsync(int id)
        {
            var admin = await _context.Admins.Include(a=> a.Specialties)
        .FirstAsync(a=> a.AdminId == id);

            var AdminDetails = new AdminDetails
            {
                FullName =admin.FullName,
                Email = admin.Email,
                Specialties =admin.Specialties

            };

            return AdminDetails;
        }
        public async Task<int> UpdateAsync(int id, UpdateAdminRequest updateadmin)
        {
            var existingAdmin = await _context.Admins.FirstOrDefaultAsync(a => a.AdminId == id);
            existingAdmin.FullName = updateadmin.FullName;
            existingAdmin.Email = updateadmin.Email;
            await _context.SaveChangesAsync();
            return existingAdmin.AdminId;
        }
        public async Task DeleteAsync(int id)
        {
            var existingAdmin = _context.Admins.Find(id);
 
                _context.Admins.Remove(existingAdmin);
                await _context.SaveChangesAsync();
                 
        }

        public async Task<Doctor?> FindDoctor(int doctorId)
        {
            return await _context.Doctors.FindAsync(doctorId);
        }
        public async Task AddDoctor(int doctorId, int specialtyId)
        {
            var doctor = await FindDoctor(doctorId);

            if (doctor == null)
                return;

            doctor.status = "Approved";

            await _context.SaveChangesAsync();
        }
        public async Task DeleteDoctor(int doctorId)
        {
            var doctor = await FindDoctor(doctorId);

            if (doctor == null)
                return;  
            doctor.status= "Pending";

            await _context.SaveChangesAsync();
        }
    }
}
