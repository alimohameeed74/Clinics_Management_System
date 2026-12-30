namespace Clinics_Management_System.Services.Interfaces
{
    public interface IHolidayService
    {
        Task<bool> IsPublicHoliday(DateOnly date,CancellationToken ct =default);
    }
}
