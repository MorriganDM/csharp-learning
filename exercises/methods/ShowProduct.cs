using System;

namespace MethodsPractice;

class Program
{
    static void Main(string[] args)
    {
        ShowProduct("Teclado", 15);
        ShowProduct("Mouse", 8);
    }

    static void ShowProduct(string product, int stock)
    {
        Console.WriteLine($"Produto: {product} | Estoque: {stock}");
    }
}
