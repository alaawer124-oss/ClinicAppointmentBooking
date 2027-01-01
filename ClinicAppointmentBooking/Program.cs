
using ClinicAppointmentBooking.AppDbContext;
using ClinicAppointmentBooking.Entities;
using ClinicAppointmentBooking.Repositories;
using ClinicAppointmentBooking.Repositorty;
using ClinicAppointmentBooking.Services;
using ClinicAppointmentBooking.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi;
using System.Reflection.Metadata;


namespace ClinicAppointmentBooking
{
    public class Program
    {
        //user->controller(fat controller to thin controller)->repository(abstraction layer)->dbcontext->database
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var jwt = builder.Configuration .GetSection("Jwt").Get<JwtSettings>();
            builder.Services.AddSingleton(jwt!);
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = jwt!.Issuer,
                    ValidAudience = jwt.Audience,

                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwt.Key))
                };
            });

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

            builder.Services.AddSingleton<IPasswordHasher<Admin>, PasswordHasher<Admin>>();
            builder.Services.AddSingleton<IPasswordHasher<Doctor>, PasswordHasher<Doctor>>();
            builder.Services.AddSingleton<IPasswordHasher<Patient>, PasswordHasher<Patient>>();
            builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
            builder.Services.AddSingleton<ITokenService, TokenService>();


            // Add Controllers

            builder.Services.AddControllers();

            // Add Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(
                options =>
                {
                    options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                    });
                    options.AddSecurityRequirement
                          (document => new OpenApiSecurityRequirement
                          {
                              [new OpenApiSecuritySchemeReference("bearer", document)] = []
                          }
                          );
                }
                );


            // bulider.Services.AddSingleton<,>
            // Add OpenAPI
            builder.Services.AddOpenApi();


            var app = builder.Build();
            //add swagger
            app.UseSwagger();
            app.UseSwaggerUI();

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
