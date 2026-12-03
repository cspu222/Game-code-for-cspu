
using System;
using System.Collections.Generic;

public class InventorySystem
{
    private List<string> items = new List<string>();

    public int Coins = 0;

    public void AddItem(string item)
    {
        items.Add(item);
        Console.WriteLine(item + " added to inventory!");
    }

    public void ShowInventory()
    {
        Console.WriteLine("\n=== INVENTORY ===");

        if (items.Count == 0)
        {
            Console.WriteLine("Inventory is empty!");
        }

        foreach (string item in items)
        {
            Console.WriteLine("- " + item);
        }

        Console.WriteLine("Coins: " + Coins);
    }

    public void AddCoins(int amount)
    {
        if (amount > 0)
        {
            Coins += amount;
            Console.WriteLine(amount + " coins collected!");
        }
    }

    public void BuyItem(string item, int price)
    {
        if (price > 0 && Coins >= price)
        {
            Coins -= price;
            items.Add(item);
            Console.WriteLine("Purchased: " + item);
        }
        else
        {
            Console.WriteLine("Not enough coins!");
        }
    }
}
