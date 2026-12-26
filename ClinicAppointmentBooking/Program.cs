
using ClinicAppointmentBooking.AppDbContext;
using ClinicAppointmentBooking.Repositories;
using ClinicAppointmentBooking.Repositorty;
using Microsoft.EntityFrameworkCore;


namespace ClinicAppointmentBooking
{
    public class Program
    {
        //user->controller(fat controller to thin controller)->repository(abstraction layer)->dbcontext->database
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            // make Repository available
            var connectionString =
                 builder.Configuration.GetConnectionString("DefaultConnection");

            // Register DbContext
            builder.Services.AddDbContext<AppointmentDbContect>(options =>
                options.UseSqlServer(connectionString));


            builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
            builder.Services.AddScoped<IAdminRepository, AdminRepository>();
            builder.Services.AddScoped<IPatientRepository, PatientRepository>();
            builder.Services.AddScoped<ISpecialtyRepository, SpecialtyRepository>();


            // Add Controllers

            builder.Services.AddControllers();
            //
           // bulider.Services.AddSingleton<,>

            // Add OpenAPI
            builder.Services.AddOpenApi();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
