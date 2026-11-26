using System;

class StockControl
{
    static void Main(string[] args)
    {
        int stockTotal = 10;

        while (stockTotal > 0)
        {
            stockTotal--;

            Console.WriteLine("Current stock: " + stockTotal);

            if (stockTotal == 3)
            {
                Console.WriteLine("Stock is too low!");
                break;
            }
        }
    }
}
