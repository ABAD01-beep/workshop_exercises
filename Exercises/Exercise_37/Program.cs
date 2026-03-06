using System;

namespace Exercise_37
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese ubicación de los caballos: ");
            string input = Console.ReadLine() ?? "";

            string[] horses = input.Split(',');

            for (int i = 0; i < horses.Length; i++)
            {
                string h1 = horses[i].Trim();

                int col1 = h1[0] - 'A';
                int row1 = int.Parse(h1[1].ToString());

                Console.Write($"Analizando Caballo en {row1}{h1[0]} => ");

                for (int j = 0; j < horses.Length; j++)

                {
                    if (i == j) continue;

                    string h2 = horses[j].Trim();

                    int col2 = h2[0] - 'A';
                    int row2 = int.Parse(h2[1].ToString());

                    int dRow = Math.Abs(row1 - row2);
                    int dCol = Math.Abs(col1 - col2);

                    if ((dRow == 2 && dCol == 1) || (dRow == 1 && dCol == 2))
                    {

                        Console.Write($"Conflicto con {row2}{h2[0]} ");

                    }
                }

                Console.WriteLine();
            }
        }
    }
}
