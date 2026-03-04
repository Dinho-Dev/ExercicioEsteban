using System;

class Program
{
    static void Main()
    {
        int a = Convert.ToInt32(Console.ReadLine());
        int b = Convert.ToInt32(Console.ReadLine());
        int c = Convert.ToInt32(Console.ReadLine());

        if (a > 0 && b > 0 && c > 0)
        {
            int soma = a + b + c;
            Console.WriteLine($"Soma = {soma}");
        }
        else
        {
            Console.WriteLine("Erro: todos os números devem ser positivos.");
        }
    }
}