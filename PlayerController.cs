
using System;

public class PlayerController
{
    public string Name = "CSPU Hero";
    public int Health = 100;
    public int Level = 1;
    public int Coins = 0;

    public void ShowStatus()
    {
        Console.WriteLine("\n=== PLAYER STATUS ===");
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Health: " + Health);
        Console.WriteLine("Level: " + Level);
        Console.WriteLine("Coins: " + Coins);
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;

        if (Health < 0)
            Health = 0;

        Console.WriteLine("Damage received: " + damage);
    }

    public void CollectCoins(int amount)
    {
        Coins += amount;
        Console.WriteLine("Coins collected: " + amount);
    }

    public void LevelUp()
    {
        Level++;
        Health = 100;

        Console.WriteLine("LEVEL UP!");
        Console.WriteLine("Current Level: " + Level);
    }
}
