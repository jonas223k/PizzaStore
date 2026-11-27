using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaStore
{
    public class Order
    {
        public Pizza pizza { get; set; }
        public Costumer costumer { get; set; }

        public Order(Pizza pizzaItem, Costumer costumerItem)
        {
            pizza = pizzaItem;
            costumer = costumerItem;
        }
        public override string ToString()
        {
            return $"Order: Pizza: {pizza}, Costumer: {costumer}";

        }
        public double CalculateTotalPrice(double pizzaPrice)
        {
            return pizzaPrice + (pizzaPrice * 0.25) + 40;
        }
        public void PrintOrder()
        {
            Console.WriteLine($"Pizza: {pizza}, Kunde: {costumer}");

        }
        public void AddTopping(string topping)
        {
            Console.WriteLine($"Topping '{topping}' added to the order for {costumer}.");
        }

    }
}

