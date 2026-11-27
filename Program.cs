using PizzaStore;

Costumer costumer1 = new Costumer("John Doe", "123-456-7890", "john.doe@example.com");
Costumer costumer2 = new Costumer("Jane Smith", "987-654-3210", "jane.smith@example.com");
Costumer costumer3 = new Costumer("Alice Johnson", "555-123-4567", "alice.johnson@example.com");

Pizza pizza1 = new Pizza("Margherita", 9.99, "size");
Pizza pizza2 = new Pizza("Pepperoni", 12.99, "size");
Pizza pizza3 = new Pizza("Hawaiian", 11.99, "size");

Order order1 = new Order(pizza1, costumer1);
Order order2 = new Order(pizza2, costumer2);
Order order3 = new Order(pizza3, costumer3);

Console.WriteLine(pizza1);
Console.WriteLine(costumer1);
Console.WriteLine($"Total Price for Order 1: {order1.CalculateTotalPrice(pizza1._price)}");
Console.WriteLine("------------------------------");

Console.WriteLine(pizza2);
Console.WriteLine(costumer2);
Console.WriteLine($"Total Price for Order 2: {order2.CalculateTotalPrice(pizza2._price)}");
Console.WriteLine("------------------------------");

Console.WriteLine(pizza3);
Console.WriteLine(costumer3);
Console.WriteLine($"Total Price for Order 3: {order3.CalculateTotalPrice(pizza3._price)}");
Console.WriteLine("------------------------------");



Tilbud tilbud = new Tilbud(pizza1, pizza2, pizza3, costumer1);
Console.WriteLine(tilbud.ToString());
Console.WriteLine($"Total Pris for Tilbudet: {tilbud.CalculateTotalPrice()}");

List<string> menuItems = new List<string>()
{
    "Add new pizza to the menu",
    "Add topping to pizza",
    "Delete pizza",
    "Update pizza",
    "Search pizza",
    "Display pizza menu"
};
Menu manu = new Menu();
int choice = manu.MenuChoice(menuItems);

Console.WriteLine($"Du valgte nummer {choice}: {menuItems[choice - 1]}");

if (choice == 1)
{
    Console.WriteLine("Vælg pizza:");
    Console.WriteLine("1. Margherita");
    Console.WriteLine("2. Pepperoni");
    Console.WriteLine("3. Hawaiian");
    string name = Console.ReadLine();
    Console.WriteLine("vælg en størrelse:");
    Console.WriteLine("1. Small");
    Console.WriteLine("2. Medium");
    Console.WriteLine("3. Large");

    string size = Console.ReadLine();
    Console.WriteLine($"Ny pizza tilføjet");
}
if (choice == 2)
{
    Console.WriteLine("Vælg pizza:");
    Console.WriteLine("1. Margherita");
    Console.WriteLine("2. Pepperoni");
    Console.WriteLine("3. Hawaiian");

    int pizzaChoice = int.Parse(Console.ReadLine());

    Console.Write("Skriv topping: ");
    string topping = Console.ReadLine();

    if (pizzaChoice == 1)
    {
        order1.AddTopping(topping);
        Console.WriteLine(pizza1);
    }
    else if (pizzaChoice == 2)
    {
        order2.AddTopping(topping);
        Console.WriteLine(pizza2);
    }
    else if (pizzaChoice == 3)
    {
        order3.AddTopping(topping);
        Console.WriteLine(pizza3);
    
    }
}





