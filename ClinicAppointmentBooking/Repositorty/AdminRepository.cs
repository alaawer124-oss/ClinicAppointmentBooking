using ClinicAppointmentBooking.AppDbContext;
using ClinicAppointmentBooking.Dto;
using ClinicAppointmentBooking.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointmentBooking.Repositorty
{
    public class AdminRepository : IAdminRepository
    {
        private readonly AppointmentDbContect _context;
        private readonly IPasswordHasher<Admin> _adminHasher;
        public AdminRepository(AppointmentDbContect context, IPasswordHasher<Admin> adminHasher)
        {
            _context = context;
            _adminHasher = adminHasher;
        }

        public async Task<Admin?> CheckEmailAsync(string email) 
        { 
           return await _context.Admins.FirstOrDefaultAsync(a => a.Email == email);
        }
        public async Task<Admin?> GetByIdAsync(int id)
        {
            return await _context.Admins
                .FirstOrDefaultAsync(a => a.AdminId == id);
        }

        public async Task<int> AddAsync(AdminResponse adminRes)
        {
            //علشان نتأكد إن كل ID المستخدم بعته موجود في Database، ومفيش ID غلط.
            var specialties = await _context.Specialties.Where(s => adminRes.SpecialtyIds.Contains(s.SpecialtyId)).ToListAsync();
            // Convert AdminDTO to Admin entity
            var newAdmin = new Admin
            {
                FullName = adminRes.FullName,
                Email = adminRes.Email,
                // Convert plain password to Hash
                PasswordHash = _adminHasher.HashPassword(
                null!,
                adminRes.Password
            ),
                Specialties = specialties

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
