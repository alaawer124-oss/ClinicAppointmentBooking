using ClinicAppointmentBooking.Dto;
using ClinicAppointmentBooking.Entities;
using ClinicAppointmentBooking.Repositories;
using ClinicAppointmentBooking.Repositorty;
using ClinicAppointmentBooking.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointmentBooking.Controllers
{
    public class PatientLoginController : ControllerBase
    {
        private readonly IPatientRepository _patient;
        private readonly IPasswordHasher<Patient> _patientHasher;
        private readonly ITokenService _tokens;

        public PatientLoginController(
            IPatientRepository patient,
            IPasswordHasher<Patient> patientHasher,
            ITokenService tokens)
        {
            _patient = patient;
            _patientHasher = patientHasher;
            _tokens = tokens;
        }

        [HttpPost("/login/patient")]
        public async Task<IActionResult> Login(loginrequest request)
        {
            // Check Email
            var patient = await _patient.CheckEmailAsync(request.Email);

            if (patient == null)
                return Unauthorized("Email or Password incorrect");

            // Check Password
            var result = _patientHasher.VerifyHashedPassword(
                patient,
                patient.PasswordHash,
                request.Password);

            if (result == PasswordVerificationResult.Failed)
                return Unauthorized("Email or Password incorrect");

            // Generate Token
            var (token, expires) = await _tokens.GetTokenAsync(
                patient.PatientId,
                patient.Email,
                "Patient");

            return Ok(new
            {
                token,
                expires,
                role = "Patient"
            });
        }
    }
}
