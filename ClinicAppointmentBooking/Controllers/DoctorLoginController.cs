using ClinicAppointmentBooking.Entities;
using ClinicAppointmentBooking.Repositories;
using ClinicAppointmentBooking.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using ClinicAppointmentBooking.Dto;

namespace ClinicAppointmentBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorLoginController : ControllerBase
    {
        private readonly IDoctorRepository _doctor;
        private readonly IPasswordHasher<Doctor> _doctorHasher;
        private readonly ITokenService _tokens;

        public DoctorLoginController(
            IDoctorRepository doctor,
            IPasswordHasher<Doctor> doctorHasher,
            ITokenService tokens)
        {
            _doctor = doctor;
            _doctorHasher = doctorHasher;
            _tokens = tokens;
        }

        [HttpPost("/login/doctor")]
        public async Task<IActionResult> Login(loginrequest request)
        {
            // Check Email
            var doctor = await _doctor.CheckEmailAsync(request.Email);

            if (doctor == null)
                return Unauthorized("Email or Password incorrect");

            // Check Password
            var result = _doctorHasher.VerifyHashedPassword(
                doctor,
                doctor.PasswordHash,
                request.Password);

            if (result == PasswordVerificationResult.Failed)
                return Unauthorized("Email or Password incorrect");

            // Generate Token
            var (token, expires) = await _tokens.GetTokenAsync(  doctor.DoctorId, doctor.Email, "Doctor");

            return Ok(new
            {
                token,
                expires,
                role = "Doctor"
            });
        }
    }
}