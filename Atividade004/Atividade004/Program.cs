using System;

class Program
{
    static void Main()
    {
        double n1 = Convert.ToDouble(Console.ReadLine());
        double n2 = Convert.ToDouble(Console.ReadLine());
        double n3 = Convert.ToDouble(Console.ReadLine());

        double media = (n1 * 2 + n2 * 3 + n3 * 5) / 10;

        Console.WriteLine($"Média = {media}");
    }
}