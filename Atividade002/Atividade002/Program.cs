using System;

namespace DistanciaEntrePontos
{
    class Program
    {
        static void Main()
        {
            Console.Write("Digite o valor de x1: ");
            double x1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite o valor de y1: ");
            double y1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite o valor de x2: ");
            double x2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite o valor de y2: ");
            double y2 = Convert.ToDouble(Console.ReadLine());

            double distancia = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));

            Console.WriteLine($"A distância entre os pontos é: {distancia}");
        }
    }
}