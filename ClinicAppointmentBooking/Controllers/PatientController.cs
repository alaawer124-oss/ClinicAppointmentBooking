using ClinicAppointmentBooking.Dto;
using ClinicAppointmentBooking.Entities;
using ClinicAppointmentBooking.Repositorty;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client.NativeInterop;
using System.Numerics;

namespace ClinicAppointmentBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Patient")]
    public class PatientController : ControllerBase
    {
        private readonly IPatientRepository _patient;
        public PatientController(IPatientRepository patient)
        {
            _patient = patient;
        }
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> CreatePatient(PatientResponse patientdto)
        {
            var exist = await _patient.CheckEmailAsync( patientdto.Email);
            if (exist != null)
                return BadRequest("Email already exists");
            int id = await _patient.AddAsync(patientdto);
            return CreatedAtAction(nameof(GetPatientDetails), new { id = id }, patientdto);

        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetPatientDetails(int id)
        {
            var patient = await _patient.GetByIdAsync(id);
            if (patient == null)
                return NotFound();
            var patientDe = await _patient.GetDetailAsync(id);
         
            return Ok(patient);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutPatient(int id,UpdatePatientRequest updatePatient)
        {
            var patient = await _patient.GetByIdAsync(id);
            if (patient == null)
                return NotFound();
            var exist = await _patient.CheckEmailAsync(updatePatient.Email);
            if (exist != null)
                return BadRequest("Email already exists");
            int result = await _patient.UpdateAsync(id, updatePatient);
            return NoContent();
        }
        [HttpDelete("{id:int}")]
        public async Task <IActionResult> DeletePatient(int id)
        {
            var patient = await _patient.GetByIdAsync(id);
            if (patient == null)
                return NotFound();

            await _patient.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("specialties")]
        public async Task<IActionResult> GetSpecialties()
        {
            var specialties = await _patient.GetSpecialtiesAsync();

            return Ok(specialties);
        }
        [HttpGet("specialties/{specialtyId}/doctors")]
        public async Task<IActionResult> GetDoctors(int specialtyId)
        {
            var doctors = await _patient.GetDoctorsBySpecialtyAsync(specialtyId);

            return Ok(doctors);
        }
        [HttpPost("book")]
        public async Task<IActionResult> Book(AppointmentRequest request)
        {
            var result = await _patient.AddAppointmentBooking(request);

            if (!result)
                return BadRequest("Doctor unavailable or reached 30 patients.");

            return Ok("Appointment booked successfully.");
        }
    }        
}
