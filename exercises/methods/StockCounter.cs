using System;
using System.Text;

namespace MethodsPractice;

public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Pedido 1: " + HasEnoughStock(15, 8)); 
        Console.WriteLine("Pedido 2: " + HasEnoughStock(5, 10)); 

    }

    static bool HasEnoughStock(int availableStock, int requestedQuantity)
    {
        return availableStock >= requestedQuantity; //true
    }
}