using System;

class Program
{
    static void Main(string[] args)
    {
        int[] orders = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        for (int i = 0; i < orders.Length; i++)
        {
            int order = orders[i];

            if (order % 2 == 0)
            {
                continue;
            }

            Console.WriteLine("Processando pedido " + order);
        }
    }
}
