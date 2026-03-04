using System;
class Atividade001
{
    static void Main()
    {
        int n1, n2, som, sub, mul, div = 0;
        Console.WriteLine("Digite um numero: ");
        n1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Digite outro numero: ");
        n2 = Convert.ToInt32(Console.ReadLine());
        som = n1 + n2;
        sub = n1 - n2;
        mul = n1 * n2;
        div = n1 / n2;
        Console.WriteLine($"A Soma é: {som}");
        Console.WriteLine($"A Subtração é: {sub}");
        Console.WriteLine($"A Multiplicação é: {mul}");
        Console.WriteLine($"A Divisão é: {div}");
    }
}
