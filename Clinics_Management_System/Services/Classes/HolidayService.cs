using Clinics_Management_System.DTOs.Holidays;
using Clinics_Management_System.Services.Interfaces;
using Clinics_Management_System.Settings;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace Clinics_Management_System.Services.Classes
{
    public class HolidayService : IHolidayService
    {
        private readonly IOptions<HolidayApiSettings> _settings;
        private readonly HttpClient _httpClient;

        public HolidayService(IOptions<HolidayApiSettings> settings, HttpClient httpClient)
        {
            _settings = settings;
            _httpClient = httpClient;
        }
        public async Task<bool> IsPublicHoliday(DateOnly date, CancellationToken ct)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/v4/Holidays/{_settings.Value.CountryCode}/{date.Year}", ct);
                if (!response.IsSuccessStatusCode)
                {
                    return false;
                }

                //Json --> DTO
                var holidays = await response.Content.ReadFromJsonAsync<List<PublicHolidayDto>>(ct) ?? [];

                return holidays.Any(h => h.Date == date && (h.HolidayTypes?.Contains("Public") ?? true));
            }

            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                return false;
            }
        }
    }
}
