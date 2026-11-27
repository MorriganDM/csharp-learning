using System;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Total do pedido R$" + CalculateTotal(25.50m, 4));
    }

    static decimal CalculateTotal(decimal price, int quantity)
    {
        return price * quantity;
    }
}
