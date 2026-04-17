namespace WeatherApi.Model;


public class CitiesWeather
{
    public int Id { get; set; }
    public string? CityName { get; set; }
    public double Temperature { get; set; }
    public DateTime CurrentDate { get; set; } = DateTime.Now;
}
