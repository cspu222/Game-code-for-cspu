
using System;

class Program
{
    static void Main()
    {
        int playerHealth = 100;
        int enemyHealth = 80;

        Console.WriteLine("=== CSPU ADVENTURE ===");
        Console.WriteLine("An enemy appeared!");

        while (playerHealth > 0 && enemyHealth > 0)
        {
            Console.WriteLine("\n1. Attack");
            Console.WriteLine("2. Heal");
            Console.WriteLine("3. Run");

            Console.Write("Choose: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                enemyHealth -= 25;
                Console.WriteLine("You attacked the enemy!");
            }
            else if (choice == "2")
            {
                playerHealth = Math.Min(100, playerHealth + 20);
                Console.WriteLine("Health restored!");
            }
            else if (choice == "3")
            {
                Console.WriteLine("You escaped!");
                return;
            }
            else
            {
                Console.WriteLine("Invalid choice!");
                continue;
            }

            if (enemyHealth > 0)
            {
                playerHealth -= 15;
                Console.WriteLine("Enemy attacked you!");
            }

            Console.WriteLine("Player Health: " + playerHealth);
            Console.WriteLine("Enemy Health: " + enemyHealth);
        }

        if (playerHealth <= 0)
            Console.WriteLine("GAME OVER!");
        else
            Console.WriteLine("VICTORY! Enemy defeated!");
    }
}
