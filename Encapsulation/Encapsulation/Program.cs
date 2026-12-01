
using System;

class Program
{
    static void Main(string[] args)
    {
        // Crie uma instância de Product.
        Product flipflop = new Product();
        Product pants = new Product();
        Product underwear = new Product();

        // Chame ShowStock().
        flipflop.ShowStock("flip-flops");
        flipflop.ChangeStock(-5);
        flipflop.ShowStock("flip-flops");

        pants.ShowStock("pants");
        pants.ChangeStock(+20);
        pants.ShowStock("pants");

        underwear.ShowStock("underwear");
        underwear.ChangeStock(-9);
        underwear.ShowStock("underwear");
    }
}

class Product
{
    // Declare o campo stock.
    private int stock = 10;

    // Implemente o método ShowStock().
    public void ShowStock(string name)
    {
        Console.WriteLine($"{name} in stock: {stock}");
    }

    public void ChangeStock(int amount)
    {
        stock = stock + amount;
    }


}
