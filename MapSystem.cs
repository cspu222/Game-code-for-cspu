
using System;

public class MapSystem
{
    string[] locations =
    {
        "Green Forest",
        "Dark Cave",
        "Mountain",
        "Hidden Village",
        "Ancient Temple"
    };

    public void ShowMap()
    {
        Console.WriteLine("\n=== CSPU WORLD MAP ===");

        for (int i = 0; i < locations.Length; i++)
        {
            Console.WriteLine((i + 1) + ". " + locations[i]);
        }
    }

    public void Explore(int choice)
    {
        if (choice >= 1 && choice <= locations.Length)
        {
            Console.WriteLine("\nYou entered: " + locations[choice - 1]);
            Console.WriteLine("Explore this mysterious location!");
        }
        else
        {
            Console.WriteLine("Invalid location!");
        }
    }
}

class Program
{
    static void Main()
    {
        MapSystem map = new MapSystem();

        map.ShowMap();

        Console.Write("\nChoose location (1-5): ");

        int choice;

        if (int.TryParse(Console.ReadLine(), out choice))
        {
            map.Explore(choice);
        }
        else
        {
            Console.WriteLine("Invalid input!");
        }
    }
}
