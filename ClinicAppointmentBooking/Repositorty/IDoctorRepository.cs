using ClinicAppointmentBooking.AppDbContext;
using ClinicAppointmentBooking.Dto;
using ClinicAppointmentBooking.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace ClinicAppointmentBooking.Repositories
{
    public interface IDoctorRepository
    {

        Task<Doctor?> CheckEmailAsync(DoctorResponse doctorRes);
        Task<Doctor?> CheckEmailUpAsync(UpdateDoctorRequest updatedoctor);
        Task<int> AddAsync(DoctorResponse doctor);
        Task<Doctor> GetByIdAsync(int id);
        Task<DoctorDetails> GetDetailAsync(int id);
        Task<int> UpdateAsync(int id, UpdateDoctorRequest updatedoctor);
       Task DeleteAsync(int id);
        Task<List<Appointment>> GetAppointmentsAsync(int id);
        Task<List<Doctor>> GetAllDoctorsAsync(int specialtyId);




    }
}

