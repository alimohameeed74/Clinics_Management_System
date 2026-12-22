
using ClinicManagement;
using Clinics_Management_System.Contexts;
using Clinics_Management_System.Profiles;
using Clinics_Management_System.Repositories.Classes;
using Clinics_Management_System.Repositories.Interfaces;
using Clinics_Management_System.Services.Classes;
using Clinics_Management_System.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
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
                    new JsonStringEnumConverter()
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
            #endregion
            #region Services
            builder.Services.AddScoped<IClinicService,ClinicService>();
            builder.Services.AddScoped<IDoctorService,DoctorService>();
            #endregion


            var app = builder.Build();
            await app.MigrateAndSeedAsync();

            // Configure the HTTP request pipeline.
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
