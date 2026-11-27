using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaStore
{
    public class Pizza
    {
        public string _name;
        public double _price;
        public string _size;
        public Pizza(string name, double price, string size)
        {
            _name = name;
            _price = price;
            _size = size;
        }
        public override string ToString()
        {
            return $"Pizza: {_name}, Price: {_price}, Size: {_size}";
        }
        enum PizzaSize
        {
            Small,
            Medium,
            Large
        }
    }
}
