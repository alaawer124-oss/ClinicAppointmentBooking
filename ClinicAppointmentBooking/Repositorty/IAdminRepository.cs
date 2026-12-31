using ClinicAppointmentBooking.Dto;
using ClinicAppointmentBooking.Entities;

namespace ClinicAppointmentBooking.Repositorty
{
    public interface IAdminRepository
    {
        Task<Admin?> CheckEmailAsync(string email);
        Task<Admin?> GetByIdAsync(int id);
        Task<int> AddAsync(AdminResponse admin);
        Task<AdminDetails> GetDetailAsync(int id);
        

      Task<int> UpdateAsync(int id, UpdateAdminRequest updateadmin);
        Task DeleteAsync( int id);
        Task<Doctor?> FindDoctor(int doctorId);


        Task AddDoctor ( int doctorId,int specialtyId);
        Task DeleteDoctor(int doctorId);


    }
}
