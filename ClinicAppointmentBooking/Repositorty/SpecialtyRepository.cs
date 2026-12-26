using ClinicAppointmentBooking.AppDbContext;
using ClinicAppointmentBooking.Dto;
using ClinicAppointmentBooking.Entities;
using Microsoft.EntityFrameworkCore;
namespace ClinicAppointmentBooking.Repositorty
{
    public class SpecialtyRepository : ISpecialtyRepository
    {
        private readonly AppointmentDbContect _context;
        public SpecialtyRepository(AppointmentDbContect context)
        {
            _context = context;
        }
        public async Task<int> AddAsync(SpecialtyResponse specialty)
        {
            var newSpecialty = new Specialty
            {
              Name = specialty.Name,
               Description = specialty.Description
            };
            await _context.Specialties.AddAsync(newSpecialty);
            await _context.SaveChangesAsync();
            return newSpecialty.SpecialtyId;
        }
        public async Task<Specialty> GetSpecialtyById(int id)
        {
            var specialty = await _context.Specialties.FirstOrDefaultAsync(s => s.SpecialtyId == id);
            return specialty;
        }
        public async Task<int> UpdateAsync(int id, SpecialtyResponse specialty)
        {
            var existingSpecialty = _context.Specialties.FirstOrDefault(s => s.SpecialtyId == id);
            if (existingSpecialty != null)
            {
                existingSpecialty.Name = specialty.Name;
                existingSpecialty.Description = specialty.Description;
                await _context.SaveChangesAsync();
            }
            return existingSpecialty.SpecialtyId;
        }

        public async Task DeleteAsync(int id)
        {
            var existingSpecialty = await _context.Specialties.FirstOrDefaultAsync(s => s.SpecialtyId == id);
            if (existingSpecialty != null)
            {
                _context.Specialties.Remove(existingSpecialty);

                await _context.SaveChangesAsync();
            }

        }

        public async Task<IEnumerable<Specialty>> GetAllSpecialties()
        {
           var specialties = await _context.Specialties.ToListAsync();
            return specialties;
        }

      

      
    }
}
