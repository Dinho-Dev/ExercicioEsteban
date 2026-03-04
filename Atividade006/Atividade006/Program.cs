using System;

class Program
{
    static void Main()
    {
        int a = Convert.ToInt32(Console.ReadLine());
        int b = Convert.ToInt32(Console.ReadLine());
        int c = Convert.ToInt32(Console.ReadLine());

        int maior = a;

        if (b > maior)
            maior = b;

        if (c > maior)
            maior = c;

        Console.WriteLine($"Maior = {maior}");
    }
}