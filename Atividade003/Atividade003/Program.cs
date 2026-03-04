using System;

class Program
{
    static void Main()
    {
        int A = Convert.ToInt32(Console.ReadLine());
        int B = Convert.ToInt32(Console.ReadLine());
        int C = Convert.ToInt32(Console.ReadLine());

        int R = (A + B) * (A + B);
        int S = (B + C) * (B + C);
        int D = R + S;

        Console.WriteLine($"D = {D}");
    }
}