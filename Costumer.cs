using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PizzaStore
{
    public class Costumer

    {
        public string _name;
        public string _telefon;
        public string _email;

        
        
        public Costumer(string name, string telefon, string email)
        {
            _name = name;
            _telefon = telefon;
            _email = email;
        }
        public override string ToString()
        {
            return $"Costumer: {_name}, Phone: {_telefon}, Email: {_email}";
        }
    }
}