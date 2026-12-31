namespace ClinicAppointmentBooking.Services
{
    public interface ITokenService
    {
        Task<(string Token, DateTime Expires)> GetTokenAsync(int id, string email, string role);
    }
}
