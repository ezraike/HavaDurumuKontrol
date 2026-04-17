using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using WeatherApi.Data;
using WeatherApi.Model;

namespace WeatherApi.Controllers
{
    [Route("api/weather")]
    [ApiController]
    public class WeatherDbController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly HttpClient _http;

        public WeatherDbController(AppDbContext context)
        {
            _context = context;
            _http = new HttpClient();
        }

        [HttpGet]
        public IActionResult VeriGetir()
        {
            var veriler = _context.CitiesWeather.ToList();
            return Ok(veriler);
        }

        [HttpPost]
        public async Task<IActionResult> GetWeather(string city, double lat, double lon)
        {
            try
            {
                string url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current_weather=true";

                var response = await _http.GetStringAsync(url);

                // Debugging için JSON'u görelim
                Console.WriteLine($"API Response: {response}");

                var json = JsonDocument.Parse(response);

                // Önce current_weather'ın varlığını kontrol et
                if (!json.RootElement.TryGetProperty("current_weather", out JsonElement currentWeather))
                {
                    return BadRequest("API yanıtında 'current_weather' bulunamadı");
                }

                // Temperature'ı al
                if (!currentWeather.TryGetProperty("temperature", out JsonElement temperatureElement))
                {
                    return BadRequest("API yanıtında 'temperature' bulunamadı");
                }

                double temp = temperatureElement.GetDouble();

                var data = new CitiesWeather
                {
                    CityName = city,
                    Temperature = (float)temp,
                    CurrentDate = DateTime.Now
                };

                _context.CitiesWeather.Add(data);
                await _context.SaveChangesAsync();

                return Ok(data);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(500, $"API isteği başarısız: {ex.Message}");
            }
            catch (JsonException ex)
            {
                return StatusCode(500, $"JSON parse hatası: {ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Bir hata oluştu: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]

        public IActionResult VeriSil(CitiesWeather id)
        {
            var sonveri = _context.CitiesWeather.Remove(id);
            _context.SaveChanges();

            if (sonveri == null)
            {
                return NotFound("Belirtilen ID Bulunamadi!");
            }
            

            return Ok(sonveri);

        }
    }
}
