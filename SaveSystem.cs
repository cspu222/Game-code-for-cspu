
using System;
using System.IO;

public class SaveSystem
{
    public void SaveGame(int health, int level, int coins)
    {
        string data =
            health + "\n" +
            level + "\n" +
            coins;

        File.WriteAllText("savegame.txt", data);

        Console.WriteLine("Game Saved Successfully!");
    }

    public void LoadGame()
    {
        if (File.Exists("savegame.txt"))
        {
            string[] data =
                File.ReadAllLines("savegame.txt");

            Console.WriteLine("=== SAVED GAME ===");
            Console.WriteLine("Health: " + data[0]);
            Console.WriteLine("Level: " + data[1]);
            Console.WriteLine("Coins: " + data[2]);
        }
        else
        {
            Console.WriteLine("No Save Found!");
        }
    }
}

class Program
{
    static void Main()
    {
        SaveSystem save = new SaveSystem();

        save.SaveGame(100, 2, 500);
        save.LoadGame();
    }
}
