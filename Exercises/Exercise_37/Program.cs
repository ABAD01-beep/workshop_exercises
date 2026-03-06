using System;

namespace Exercise_37
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Cantidad de caballos: ");
            int n = int.Parse(Console.ReadLine() ?? "0");

            int[] positions = new int[n];

            Console.WriteLine("Ingrese las posiciones:");

            for (int i = 0; i < n; i++)
            {
                positions[i] = int.Parse(Console.ReadLine() ?? "0");
            }
        }
    }
}
