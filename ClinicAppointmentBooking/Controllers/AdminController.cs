using ClinicAppointmentBooking.AppDbContext;
using ClinicAppointmentBooking.Dto;
using ClinicAppointmentBooking.Entities;
using ClinicAppointmentBooking.Repositorty;
using ClinicAppointmentBooking.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointmentBooking.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase

    {
        private readonly AppointmentDbContect _context;
        private readonly IAdminRepository _admins;
        public AdminController(IAdminRepository admin)
        {
            _admins = admin;
        }
        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult> CreateAdmin(AdminResponse adminRes)
        {
            var admin = await _admins.CheckEmailAsync(adminRes.Email);
            if (admin != null)
                return BadRequest("Email already exists");
            var id = await _admins.AddAsync(adminRes);
            return CreatedAtAction(nameof(GetAdminById), new { id }, adminRes);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<AdminDetails>> GetAdminById(int id)
        {
            var admin = await _admins.GetByIdAsync(id);
            if (admin == null)
                return NotFound();
            var adminDe = await _admins.GetDetailAsync(id);
            return Ok(adminDe);

        }
        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateAdmin(int id, UpdateAdminRequest updateadmin)
        {
            //check not null then check email unquie
            var admin = await _admins.GetByIdAsync(id);
            if (admin == null)
                return NotFound();
            var adminE = await _admins.CheckEmailAsync(updateadmin.Email);
            if (adminE != null)
                return BadRequest("Email already exists");

            await _admins.UpdateAsync(id,  updateadmin);

            return NoContent();
        }


        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteAdmin(int id)
        {
            var admin = await _admins.GetByIdAsync(id);

            if (admin == null)
                return NotFound();

            await _admins.DeleteAsync(id);

            return NoContent();
        }

        [HttpGet("/GetSpecialties")]
        
        public async Task <ActionResult<IEnumerable<Specialty>>> GetSpecialties()
        {
            var specialties = await _context.Specialties.ToListAsync();
            return Ok(specialties);
        }
        [HttpGet]
        [Route("/GetDoctors") ]
        public async Task<ActionResult<IEnumerable<Doctor>>> GetDoctors()
        {
            var doctors = await _context.Doctors.ToListAsync();
            return Ok(doctors);
        }
        [HttpGet]
        [Route("/GetAdmins")]
        public async Task<ActionResult<IEnumerable<Admin>>> GetAdmins()
        {
            var admins = await _context.Admins.ToListAsync();
            return Ok(admins);
        }


        [HttpPut("doctors/{doctorId:int}/approve")]
        public async Task<IActionResult> AddDoctor(int doctorId, int specialtyId)
        {
            var doctor = await _admins.FindDoctor(doctorId);
            if (doctor == null)
                return NotFound();
            await _admins.AddDoctor(doctorId, specialtyId);

            return Ok("Doctor approved and assigned to specialty successfully.");
        }

        // Delete Doctor
        [HttpDelete("doctors/{doctorId:int}")]
        public async Task<IActionResult> DeleteDoctor(int doctorId)
        {
            var doctor = await _admins.FindDoctor(doctorId);
            if (doctor == null)
                return NotFound();
            await _admins.DeleteDoctor(doctorId);
            return NoContent();
        }

    }
}
