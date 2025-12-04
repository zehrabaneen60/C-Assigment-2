using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace Assignment2
{
    class Person
    {
        public string Name;
        public int Age;

        public void Details()
        {
            Console.WriteLine("Person Name: " + Name);
            Console.WriteLine("Person Age: " + Age);
        }
    }

    class Vehicle
    {
        public string Brand;
        public string Color;

        public Vehicle(string brand, string color)
        {
            Brand = brand;
            Color = color;
        }

        public void Brake()
        {
            Console.WriteLine(Brand + " is braking.");
        }

        public void Horn()
        {
            Console.WriteLine(Brand + " is honking.");
        }

        public void Accelerate()
        {
            Console.WriteLine(Brand + " is accelerating.");
        }
    }

    class Account
    {
        private string AccountTitle;
        private double Balance;

        public Account(string accountTitle, double balance)
        {
            AccountTitle = accountTitle;
            Balance = balance;
        }

        public void Withdraw(double amount)
        {
            if (amount > Balance)
            {
                Console.WriteLine("Not enough balance");
            }
            else
            {
                Balance -= amount;
                Console.WriteLine("Withdrawn: " + amount);
            }
        }

        public void Deposit(double amount)
        {
            Balance += amount;
            Console.WriteLine("Deposited: " + amount);
        }

        public void BalanceAvailable()
        {
            Console.WriteLine("Account Title: " + AccountTitle);
            Console.WriteLine("Balance: " + Balance);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Person p = new Person();
            p.Name = "Ali";
            p.Age = 25;
            p.Details();

            Vehicle v = new Vehicle("Toyota", "Red");
            v.Brake();
            v.Horn();
            v.Accelerate();

            Account a = new Account("John Account", 5000);
            a.BalanceAvailable();
            a.Deposit(1000);
            a.Withdraw(2000);
            a.BalanceAvailable();

            Console.ReadLine();
        }
    }
}

