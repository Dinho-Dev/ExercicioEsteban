using System;

class Program
{
    static void Main()
    {
        Console.Write("Número 1: ");
        double n1 = double.Parse(Console.ReadLine());

        Console.Write("Número 2: ");
        double n2 = double.Parse(Console.ReadLine());

        Console.Write("Operação (+ - * /): ");
        char op = char.Parse(Console.ReadLine());

        double resultado = 0;

        switch (op)
        {
            case '+': resultado = n1 + n2; break;
            case '-': resultado = n1 - n2; break;
            case '*': resultado = n1 * n2; break;
            case '/': resultado = n1 / n2; break;
            default:
                Console.WriteLine("Operação inválida");
                return;
        }

        Console.WriteLine($"Resultado = {resultado}");
    }
}