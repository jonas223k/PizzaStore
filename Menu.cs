using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace PizzaStore
{
    public class Menu
    {
        public int MenuChoice(List<string> menuItems)
        {
            for (int i = 0; i < menuItems.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {menuItems[i]}");
            }
            int choice = int.Parse(Console.ReadLine());
            return choice;
        }
        public List<string> Toppings;
        public void AddTopping(string topping)
        {
            Toppings.Add(topping);
            Console.WriteLine($"Topping '{topping}' tilføjet til menuen.");
        }
        public override string ToString()
        {
            return $"{base.ToString()} Toppings: {string.Join(", ", Toppings)}";
        }
    }
}




    




