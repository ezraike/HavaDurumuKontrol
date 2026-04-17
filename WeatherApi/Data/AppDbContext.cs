using Microsoft.EntityFrameworkCore;
using WeatherApi.Model;

namespace WeatherApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<CitiesWeather> CitiesWeather { get; set; }
}
