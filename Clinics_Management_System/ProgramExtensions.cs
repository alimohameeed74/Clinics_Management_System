using Clinics_Management_System.Contexts;
using ClinicManagement.DataSeeding;
using Microsoft.EntityFrameworkCore;
using Clinics_Management_System.DataSeeding;

namespace ClinicManagement
{
    public static class ProgramExtensions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

            var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if(pending.Count > 0)
            {
                logger.LogInformation($"Applying : {pending.Count} migrataions");
                await dbContext.Database.MigrateAsync();
            }

            var filesPath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding", "Files");
            await ClinicDataSeeder.SeedAsync(dbContext, filesPath,logger);
            await DoctorDataSeeder.SeedAsync(dbContext, filesPath,logger);
            await PatientDataSeeder.SeedAsync(dbContext, filesPath,logger);

        }
    }
}
