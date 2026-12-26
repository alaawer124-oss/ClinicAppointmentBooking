using ClinicAppointmentBooking.Dto;
using ClinicAppointmentBooking.Entities;

namespace ClinicAppointmentBooking.Repositorty
{
    public interface ISpecialtyRepository
    {
        Task<int> AddAsync(SpecialtyResponse specialty);
        Task<IEnumerable<Specialty>> GetAllSpecialties();
        Task<Specialty> GetSpecialtyById(int id);
        Task<int> UpdateAsync(int id, SpecialtyResponse specialty);
        Task DeleteAsync(int id);

    }
}
