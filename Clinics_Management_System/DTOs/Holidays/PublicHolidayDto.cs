namespace Clinics_Management_System.DTOs.Holidays
{
    public record PublicHolidayDto(DateOnly Date, string Name, string[]? HolidayTypes);
}
