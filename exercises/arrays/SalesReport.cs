using System;

class Program
{
    static void Main(string[] args)
    {
        int[] sales = { 3, 7, 2, 9, 4 };

        for (int i = 0; i < sales.Length; i++)
        {
            int sale = sales[i];

            Console.WriteLine($"Produto{i+1}: {sale} unidade(s).");
        }
    }
}
