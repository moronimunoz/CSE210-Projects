
using System;

class Program
{
    static void Main(string[] args)
    {
        // First customer and address
        Address address1 = new Address(
            "Calle 123",
            "Rosario",
            "Santa Fe",
            "Argentina"
        );

        Customer customer1 = new Customer("Victor", address1);

        // Second customer and address
        Address address2 = new Address(
            "Main Street 456",
            "Dallas",
            "Texas",
            "USA"
        );

        Customer customer2 = new Customer("John", address2);

        // Products
        Product product1 = new Product("Notebook", 101, 500, 3);
        Product product2 = new Product("Pen", 102, 100, 2);

        Product product3 = new Product("Book", 103, 800, 1);
        Product product4 = new Product("Pencil", 104, 50, 4);

        // First order
        Order order1 = new Order(customer1);

        order1.AddProduct(product1);
        order1.AddProduct(product2);

        // Second order
        Order order2 = new Order(customer2);

        order2.AddProduct(product3);
        order2.AddProduct(product4);

        // Display first order
        Console.WriteLine("FIRST ORDER");

        Console.WriteLine("Packing Label:");
        Console.WriteLine(order1.PackingLabel());

        Console.WriteLine("Shipping Label:");
        Console.WriteLine(order1.ShippingLabel());

        order1.Display();

        Console.WriteLine();

        // Display second order
        Console.WriteLine("SECOND ORDER");

        Console.WriteLine("Packing Label:");
        Console.WriteLine(order2.PackingLabel());

        Console.WriteLine("Shipping Label:");
        Console.WriteLine(order2.ShippingLabel());

        order2.Display();
    }
}
