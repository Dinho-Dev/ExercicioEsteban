using System;

class Program
{
    static void Main()
    {
        int i = 1;
        int soma = 0;

        while (i <= 100)
        {
            soma += i;
            i++;
        }

        Console.WriteLine($"Soma = {soma}");
    }
}