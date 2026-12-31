using ClinicAppointmentBooking.AppDbContext;
using ClinicAppointmentBooking.Dto;
using ClinicAppointmentBooking.Entities;
using ClinicAppointmentBooking.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;



namespace ClinicAppointmentBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Doctor")]
    public class DoctorController : ControllerBase
    {

        private IDoctorRepository _doctors;

        public DoctorController(IDoctorRepository doctor)
        {
            _doctors = doctor;

        }
        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult<Doctor>> CreateDoctor(DoctorResponse doctorRes)
        {
            var check = await _doctors.CheckEmailAsync(doctorRes.Email);
            if (check != null)
                return BadRequest("Email already exists");


            var id = await _doctors.AddAsync(doctorRes);
            return CreatedAtAction(nameof(GetDoctorById), new { id = id }, doctorRes);

        }

         [HttpGet("{id:int}")]
        public async Task<ActionResult<DoctorDetails>> GetDoctorById(int id)
        {
            var doctor = await _doctors.GetByIdAsync(id);
            if (doctor == null)

                return NotFound();
            var doctorD = await _doctors.GetDetailAsync(id);
            return Ok(doctorD);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<DoctorDetails>> UpdateDoctor(int id, UpdateDoctorRequest updateDoctor)
        {
            var doctor = await _doctors.GetByIdAsync(id);
            if (doctor == null)
                return NotFound();
            var check = await _doctors.CheckEmailAsync(updateDoctor.Email);
            if (check != null)
                return BadRequest("Email already exists");
            var updatedId = await _doctors.UpdateAsync(id, updateDoctor);
            return NoContent();
        }


        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteDoctor(int id)
        {
            var doctor = await _doctors.GetByIdAsync(id);
            if (doctor == null)
                return NotFound();
            await _doctors.DeleteAsync(id);
            return NoContent();
        }
        [HttpGet("{id:int}/appointments")]
        public async Task<ActionResult<List<Appointment>>> GetAppointments(int id)
        {
            var appointments = await _doctors.GetAppointmentsAsync(id);
            if (appointments == null)
            {
                return NotFound();
            }
            if (appointments.Count == 0)
            {
                return NoContent();
            }
            return Ok(appointments);
        }
        [HttpGet("/DoctorsInsameSpecialty /{id}")]
        public async Task<ActionResult<List<Doctor>>> GetAllDoctors(int specialtyId)
        {
            var doctors = await _doctors.GetAllDoctorsAsync(specialtyId);
            if (doctors == null)
            {
                return NotFound();
            }
            if (doctors.Count == 0)
            {
                return NoContent();
            }
            return Ok(doctors);
        }

    }
}


