using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite um número: ");
        double num = double.Parse(Console.ReadLine());

        double dobro = num * 2;
        double triplo = num * 3;
        double raiz = Math.Sqrt(num);

        Console.WriteLine($"Dobro: {dobro}");
        Console.WriteLine($"Triplo: {triplo}");
        Console.WriteLine($"Raiz quadrada: {raiz}");
    }
}