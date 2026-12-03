
using System;

public class WeatherSystem
{
    string[] weather =
    {
        "Sunny",
        "Rainy",
        "Snowy",
        "Foggy",
        "Stormy"
    };

    Random random = new Random();

    public void ChangeWeather()
    {
        int index = random.Next(weather.Length);

        Console.WriteLine("Current Weather: " + weather[index]);
    }

    public void ChangeTime()
    {
        int hour = random.Next(0, 24);

        if (hour >= 6 && hour < 18)
        {
            Console.WriteLine("Time: Day 🌞");
        }
        else
        {
            Console.WriteLine("Time: Night 🌙");
        }
    }
}

class Program
{
    static void Main()
    {
        WeatherSystem system = new WeatherSystem();

        Console.WriteLine("=== CSPU WORLD ENVIRONMENT ===");

        system.ChangeWeather();
        system.ChangeTime();
    }
}
