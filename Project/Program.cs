using System.Text.Json;
using System.Text.Json.Serialization;
public class WeatherResponse
{
    [JsonPropertyName("time")]
    public string[] Time { get; set; }
    
    [JsonPropertyName("temperature_2m_max")]
    public double[] TemperatureMax { get; set; }
    
    [JsonPropertyName("temperature_2m_min")]
    public double[] TemperatureMin { get; set; }
    
    [JsonPropertyName("precipitation_probability_max")]
    public int[] Precipitation { get; set; }

    [JsonPropertyName("wind_speed_10m_max")] 
    public double[] WindSpeed { get; set; } 
}

public class WeatherWrapper
{
    [JsonPropertyName("daily")]
    public WeatherResponse Daily { get; set; }
}

public class DailyForecast
{
    public string Date { get; set; }
    public double High { get; set; }
    public double Low { get; set; }
    public int Precipitation { get; set; }
    public double WindSpeed { get; set; }
    public string Recommendation { get; set; }
    public string Reason { get; set; }

    public DailyForecast(string date, double high, double low, int precipitation, double windspeed)
    {
        Date = date;
        High = high;
        Low = low;
        Precipitation = precipitation;
        WindSpeed = windspeed;
    }

    public void Evaluation(double minTemp, double maxTemp, int maxPrec, double maxWind)
    {
        int badConditions = 0;
        Reason = "";

        if (Low < minTemp)
        {
            badConditions++;
            Reason += "Temperature is lower than preferred. ";
        }

        if (High > maxTemp)
        {
            badConditions++;
            Reason += "Temperature is higher than preferred. ";
        }
        if (Precipitation > maxPrec)
        {
            badConditions++;
            Reason += "Precipitation is higher than preferred. ";
        }

        if (WindSpeed > maxWind)
        {
            badConditions++;
            Reason += "Wind speed is higher than preferred. ";
        }

        if (badConditions >= 3 && badConditions <= 4)
        {
            Recommendation = "Not Recommended";
        }
        else if (badConditions == 1 || badConditions == 2)
        {
            Recommendation = "Acceptable";
            
        }
        else
        {
            Recommendation = "Recommended";
            Reason = "All preferences are met";
        }
    }
}
public class Program
{
    static readonly HttpClient client = new HttpClient();

    static async Task Main()
    {
        bool continueRunning = true;
        while (continueRunning)
        {
            Console.WriteLine("\n ===== OUTDOOR ACTIVITY PLANNER =====");
            Console.WriteLine("1. Norman, Oklahoma");
            Console.WriteLine("2. Dallas, Texas");
            Console.WriteLine("3. Denver, Colorado");
            Console.WriteLine("Select a location");

            int choice = Convert.ToInt32(Console.ReadLine());

            string city = "";
            string lat = "";
            string lon = "";

            if (choice == 1)
            {
                city = "Norman, Oklahoma";
                lat = "35.22";
                lon = "-97.44";
            }
            else if (choice == 2)
            {
                city = "Dallas, Texas";
                lat = "32.78";
                lon = "-96.80";
            }
            else if (choice == 3)
            {
                city = "Denver, Colorado";
                lat = "39.74";
                lon = "-104.99";
            }
            else
            {
                Console.WriteLine("Invalid Location. Try Again");
                continue;
            }
            Console.WriteLine("Enter Outdoor Activity: ");
            string activity = Console.ReadLine();
            
            Console.WriteLine("Enter Minimum Temperature (F):");
            double minTemp = Convert.ToDouble(Console.ReadLine());
            
            Console.WriteLine("Enter Maximum Temperature (F): ");
            double maxTemp = Convert.ToDouble(Console.ReadLine());
            
            Console.WriteLine("Enter Maximum Precipitation Probably (%): ");
            int maxPrec = Convert.ToInt32(Console.ReadLine());
            
            Console.Write("Enter Maximum Wind Speed (mph):");
            double maxWind = Convert.ToDouble(Console.ReadLine());
            
            string url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&daily=temperature_2m_max,temperature_2m_min,precipitation_probability_max,wind_speed_10m_max&temperature_unit=fahrenheit&wind_speed_unit=mph&timezone=America%2FChicago&forecast_days=7";
            string json = await client.GetStringAsync(url);
            WeatherWrapper wrapper = JsonSerializer.Deserialize<WeatherWrapper>(json);

            DailyForecast[] forecast = new DailyForecast[7];

            int total_recommended = 0;
            int total_acceptable = 0;
            int totalNot_Recommended = 0;

            for (int i = 0; i < 7; i++)
            {
                forecast[i] = new DailyForecast(wrapper.Daily.Time[i], wrapper.Daily.TemperatureMax[i], wrapper.Daily.TemperatureMin[i], wrapper.Daily.Precipitation[i], wrapper.Daily.WindSpeed[i]);
                
                forecast[i].Evaluation(minTemp, maxTemp, maxPrec, maxWind);

                if (forecast[i].Recommendation == "Recommended")
                {
                    total_recommended++;
                }
                else if (forecast[i].Recommendation == "Acceptable")
                {
                    total_acceptable++;
                }
                else
                {
                    totalNot_Recommended++;
                }
            }
            Console.WriteLine("\nRetrieving weather forcast...");
            Console.WriteLine("\n Evaluating your preferences...");
            
            Console.WriteLine("\n=== Forcast Report ===");

            for (int i = 0; i < 7; i++)
            {
                Console.WriteLine("\nDate: " + forecast[i].Date);
                Console.WriteLine("Temperature: High " + forecast[i].High + "/Low " + forecast[i].Low + " (F)");
                Console.WriteLine("Rain (%): " + forecast[i].Precipitation + "%");
                Console.WriteLine("Wind (mph): " + forecast[i].WindSpeed + "mph");
                Console.WriteLine("Result: " + forecast[i].Recommendation);
                Console.WriteLine("Reason: " + forecast[i].Reason);
            }
            Console.WriteLine("\n ===Summary===");
            Console.WriteLine("Total Recommended: " + total_recommended);
            Console.WriteLine("Total Acceptable: " + total_acceptable);
            Console.WriteLine("Total Not Recommeded" + totalNot_Recommended);
            
            Console.WriteLine("\nWould you like to save this report? (Y/N): ");
            string decision = Console.ReadLine().ToUpper();

            if (decision == "Y")
            {
                using (StreamWriter file = new StreamWriter("WeatherReport.txt"))
                {
                    file.WriteLine("\n====== Outdoor Activity Planner ======");
                    file.WriteLine("Location: " + city);
                    file.WriteLine("Activity: " + activity);
                    
                    file.WriteLine("\nU==== User Preferences ====");
                    file.WriteLine("Minimum Temperature" + minTemp + "/Maximum Temperature: " + maxTemp + "(F");
                    file.WriteLine("Maximum Precipitation Chance: " + maxPrec + "(%)");
                    file.WriteLine("Maximum Wind Speed" + maxWind + "(mph)");
                    
                    file.WriteLine("\n=== Forcast Report ===");
                    
                    for (int i = 0; i < 7; i++)
                    {
                        file.WriteLine("\nDate: " + forecast[i].Date);
                        file.WriteLine("Temperature: High " + forecast[i].High + "/Low " + forecast[i].Low + " (F)");
                        file.WriteLine("Rain (%): " + forecast[i].Precipitation + "%");
                        file.WriteLine("Wind (mph): " + forecast[i].WindSpeed + "mph");
                        file.WriteLine("Result: " + forecast[i].Recommendation);
                        file.WriteLine("Reason: " + forecast[i].Reason);
                    }
                    file.WriteLine("\n=== Summary ===");
                    file.WriteLine("Total Recommended: " + total_recommended);
                    file.WriteLine("Total Acceptable: " + total_acceptable);
                    file.WriteLine("Total Not Recommeded: " + totalNot_Recommended);
                }
                Console.WriteLine("Report saved to WeatherReport.txt");
            }
            else
            {
                Console.WriteLine("This report was not saved");
            }
            
            Console.WriteLine("Would you like to evaluate another activity? (Y/N): ");
            string activityDecision = Console.ReadLine().ToUpper();

            if (activityDecision == "Y")
            {
                continueRunning =  true;
            }
            else if (activityDecision == "N")
            {
                continueRunning = false;
                Console.WriteLine("\nThank you for using the Outdoor Activity Planner!");
                Console.WriteLine("Weather data provider: Open-Meteo.");
            }
            else
            {
                Console.WriteLine("Invalid Option");
            }
        }
    }
}