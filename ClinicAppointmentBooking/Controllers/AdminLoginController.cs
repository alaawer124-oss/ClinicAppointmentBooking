using ClinicAppointmentBooking.Dto;
using ClinicAppointmentBooking.Entities;
using ClinicAppointmentBooking.Repositories;
using ClinicAppointmentBooking.Repositorty;
using ClinicAppointmentBooking.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointmentBooking.Controllers
{
    public class AdminLoginController :ControllerBase
    {
        private readonly IAdminRepository _admin;
        private readonly IPasswordHasher<Admin> _adminHasher;
        private readonly ITokenService _tokens;


        public AdminLoginController(IAdminRepository admin, IPasswordHasher<Admin> adminHasher, ITokenService tokens)
        {
            _admin = admin;
            _adminHasher = adminHasher;
            _tokens = tokens;
        }

        [HttpPost("/login/admin")]
        public async Task<IActionResult> AdminLogin(loginrequest request)
        {
            var admin = await _admin.CheckEmailAsync(request.Email);

            if (admin == null)
                return Unauthorized("Email or Password incorrect");
            // Check Password
            var result = _adminHasher.VerifyHashedPassword(
                admin,
                admin.PasswordHash,
                request.Password);
            if (result == PasswordVerificationResult.Failed)
                return Unauthorized("Email or Password incorrect");

            var (token, expires) = await _tokens.GetTokenAsync( admin.AdminId, admin.Email,"Admin");
            return Ok(new
            {
                token,
                expires,
                role = "Admin"
            });
        }
    }
}
