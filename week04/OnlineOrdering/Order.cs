
using System;
using System.Collections.Generic;

public class Order
{
    private List<Product> _product = new List<Product>();
    private Customer _customer;

    public Order(Customer customer)
    {
        _customer = customer;
    }

    public void AddProduct(Product product)
    {
        _product.Add(product);
    }

    public int CalculateTotalCost()
    {
        int total = 0;

        foreach (Product item in _product)
        {
            total += item.TotalCost();
        }

        if (_customer.GetCountry())
        {
            total += 5;
        }
        else
        {
            total += 35;
        }

        return total;
    }

    public string PackingLabel()
    {
        string items = "";

        foreach (Product item in _product)
        {
            items += item.PackingLabel() + "\n";
        }

        return items;
    }

    public string ShippingLabel()
    {
        return _customer.Display();
    }

    public void Display()
    {
        Console.WriteLine($"The cost of the order is: ${CalculateTotalCost()}");
    }
}
