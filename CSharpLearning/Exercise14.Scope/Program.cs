namespace Exercise14.Scope
{
    internal class Program
    {
        static int stock = 10;

        static void Main(string[] args)
        {
            int quantity = 3;

            RemoveStock(quantity);
            Console.WriteLine("Current stock: " + stock);
        }

        static void RemoveStock(int quantity)
        {
            stock = stock - quantity;
        }
    }
}
