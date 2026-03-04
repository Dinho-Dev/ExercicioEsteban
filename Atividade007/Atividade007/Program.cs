using System;

class Program
{
    static void Main()
    {
        int a = Convert.ToInt32(Console.ReadLine());
        int b = Convert.ToInt32(Console.ReadLine());

        if (a > b)
            Console.WriteLine(a);
        else if (b > a)
            Console.WriteLine(b);
        else
            Console.WriteLine("Números iguais");
    }
}