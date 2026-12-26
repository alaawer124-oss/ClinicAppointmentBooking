using ClinicAppointmentBooking.Entities;
using ClinicAppointmentBooking.Dto;

namespace ClinicAppointmentBooking.Repositorty

{
    public interface IPatientRepository
    {
        Task<Patient ?> CheckEmailAsync(PatientResponse patient);
        Task<Patient?> CheckEmailUpAsync(UpdatePatientRequest updatePatient);
        Task<int> AddAsync(PatientResponse patient);
        Task<Patient> GetByIdAsync(int id);
        Task<PatientDetails> GetDetailAsync(int id);
        Task<int> UpdateAsync(int id, UpdatePatientRequest updatePatient);
        Task DeleteAsync(int id);


        //Add appointmetbooking
        Task<List<Specialty>> GetSpecialtiesAsync();

        Task<List<DoctorForPatient>> GetDoctorsBySpecialtyAsync(int specialtyId);
        Task<bool> AddAppointmentBooking(AppointmentRequest request);



    }
}
