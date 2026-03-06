using System;

namespace Exercises_28
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese la viga: ");
            string beam = Console.ReadLine() ?? "";

            string result = Beam.Analyze(beam);

            Console.WriteLine(result);
        }
    }
}
