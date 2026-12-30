
using ClinicManagement;
using Clinics_Management_System.Contexts;
using Clinics_Management_System.Exceptions;
using Clinics_Management_System.Profiles;
using Clinics_Management_System.Repositories.Classes;
using Clinics_Management_System.Repositories.Interfaces;
using Clinics_Management_System.Services.Classes;
using Clinics_Management_System.Services.Interfaces;
using Clinics_Management_System.Settings;
using Clinics_Management_System.Validators.Appointments;
using Clinics_Management_System.Validators.Clinics;
using Clinics_Management_System.Validators.Doctors;
using Clinics_Management_System.Validators.Patients;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Text.Json.Serialization;

namespace Clinics_Management_System
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(
                    new JsonStringEnumConverter(
                        namingPolicy:null,
                        allowIntegerValues:false
                        )
                );
            });
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfile());
            });

            #region Repositories
            builder.Services.AddScoped(typeof(IGenericRepository<>) ,typeof(GenericRepository<>));
            builder.Services.AddScoped<IDoctorRepository ,DoctorRepository>();
            builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            #endregion
            #region Services
            builder.Services.AddScoped<IClinicService,ClinicService>();
            builder.Services.AddScoped<IDoctorService,DoctorService>();
            builder.Services.AddScoped<IPatientService,PatientService>();
            builder.Services.AddScoped<IAppointmentService,AppointmentService>();
            #endregion
            #region Validators
            builder.Services.AddValidatorsFromAssemblyContaining<CreateClinicDtoValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<CreateDoctorDtoValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<CreatePatientDtoValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<CreateAppointmentDtoValidator>();
            #endregion
            #region Public Holidays
            builder.Services.AddHttpClient<IHolidayService, HolidayService>((sp, client) =>
            {
                var settings = sp.GetRequiredService<IOptions<HolidayApiSettings>>().Value;

                //Set the base address for all requests happens for this client
                client.BaseAddress = new Uri(settings.BaseUrl);

                client.Timeout = TimeSpan.FromSeconds(5);
            });
            #endregion
            #region HttpClient
            builder.Services.Configure<HolidayApiSettings>(builder.Configuration.GetSection("HolidayApi"));

            #endregion


            builder.Services.AddExceptionHandler<GlobalExceptionHandler>().AddProblemDetails();


            var app = builder.Build();
            await app.MigrateAndSeedAsync();

            // Configure the HTTP request pipeline.
            app.UseExceptionHandler();
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
