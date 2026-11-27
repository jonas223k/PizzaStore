using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaStore
{
    public class Tilbud
    {
        public Pizza Margherita { get; set; }
        public Pizza Pepperoni { get; set; }
        public Pizza Hawaiian { get; set; }
        public Costumer Costumer { get; set; }

        public Tilbud(Pizza margherita, Pizza pepperoni, Pizza hawaiian, Costumer costumer)
        {
            Margherita = margherita;
            Pepperoni = pepperoni;
            Hawaiian = hawaiian;
            Costumer = costumer;
        }

        public override string ToString()
        {
            return $"Tilbud: Margherita: {Margherita}, Pepperoni: {Pepperoni}, Hawaiian: {Hawaiian}, Costumer: {Costumer}";
        }
        public double CalculateTotalPrice()
        {
           double totalprice = Margherita._price + Pepperoni._price + Hawaiian._price;
            return totalprice = totalprice * 0.80; // Apply 20% discount;
        }

    }
}
