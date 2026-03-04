using System;

class Program
{
    static void Main()
    {
        int contador = 0;
        int soma = 0;

        do
        {
            Console.Write("Digite um número: ");
            soma += int.Parse(Console.ReadLine());
            contador++;
        }
        while (contador < 5);

        Console.WriteLine($"Soma = {soma}");
    }
}