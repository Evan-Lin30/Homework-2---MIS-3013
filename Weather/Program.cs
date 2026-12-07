using System.Text.Json;
using System.Text.Json.Serialization;

public class WeatherResponse
{
    [JsonPropertyName("temperature")]
    public double Temperature { get; set; } = 0.0;
    
    [JsonPropertyName("windspeed")]
    public double WindSpeed { get; set; } = 0.0;
}

public class WeatherWrapper
{
    [JsonPropertyName("current_weather")]
    public WeatherResponse CurrentWeather { get; set; }
}

public class Program
{
    static readonly HttpClient client = new HttpClient();

    static async Task Main()
    {
        while (true)
        {
            Console.WriteLine("=== Weather Lookup App===");
            Console.WriteLine("\nEnter City Name (or 'exit' to quit): ");
            string city = Console.ReadLine();

            if (city == "exit") break;
            Console.WriteLine("\nEnter Latitude");
            string lat = Console.ReadLine();

            Console.WriteLine("\nEnter Longitude");
            string lon = Console.ReadLine();

            string url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current_weather=true";

            string json = await client.GetStringAsync(url);

            WeatherWrapper wrapper = JsonSerializer.Deserialize<WeatherWrapper>(json);
            
            Console.WriteLine($"Current Temperature in {city}: {wrapper.CurrentWeather.Temperature} °C");
            Console.WriteLine($"Wind Speed: {wrapper.CurrentWeather.WindSpeed} km/h");
        }
        
    }
}