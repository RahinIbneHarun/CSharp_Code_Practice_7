using System;
//using System.Collections.Generic;

namespace BankApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Predefined accounts
            BankAccount rakib = new BankAccount("101", "Rakib", 1000);
            BankAccount sakib = new BankAccount("102", "Sakib", 800);
            BankAccount akib = new BankAccount("103", "Akib", 1500);

            // Store accounts in a dictionary for easy access
            Dictionary<string, BankAccount> accounts = new Dictionary<string, BankAccount>()
            {
                { "rakib", rakib },
                { "sakib", sakib },
                { "akib", akib }
            };

            string choice = "";
            while (choice != "4")
            {
                Console.WriteLine("\n--- Bank Menu ---");
                Console.WriteLine("1. Deposit");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. Transfer");
                Console.WriteLine("4. Exit");
                Console.Write("Enter your choice: ");
                choice = Console.ReadLine();

                try
                {
                    if (choice == "1")
                    {
                        Console.Write("Enter name (rakib/sakib/akib): ");
                        string name = Console.ReadLine().ToLower();

                        Console.Write("Enter deposit amount: ");
                        double amount = double.Parse(Console.ReadLine());

                        accounts[name].Deposit(amount);
                    }
                    else if (choice == "2")
                    {
                        Console.Write("Enter name (rakib/sakib/akib): ");
                        string name = Console.ReadLine().ToLower();

                        Console.Write("Enter withdraw amount: ");
                        double amount = double.Parse(Console.ReadLine());

                        accounts[name].Withdraw(amount);
                    }
                    else if (choice == "3")
                    {
                        Console.Write("Enter sender name: ");
                        string sender = Console.ReadLine().ToLower();

                        Console.Write("Enter receiver name: ");
                        string receiver = Console.ReadLine().ToLower();

                        Console.Write("Enter transfer amount: ");
                        double amount = double.Parse(Console.ReadLine());

                        accounts[sender].Transfer(accounts[receiver], amount);
                    }
                    else if (choice == "4")
                    {
                        Console.WriteLine("Exiting...");
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice!");
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
                catch (KeyNotFoundException)
                {
                    Console.WriteLine("Account name not found.");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input! Please enter a valid number.");
                }

                // Show current status
                Console.WriteLine("\n--- Account Status ---");
                foreach (var acc in accounts.Values)
                {
                    acc.DisplayInfo();
                }
            }
        }
    }
}
