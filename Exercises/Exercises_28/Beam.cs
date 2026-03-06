
namespace Exercises_28
{
    public class Beam
    {
        public static string Analyze(string beam)
        {
            int resistance = 0;

            if (beam[0] == '%')
                resistance = 10;
            else if (beam[0] == '&')
                resistance = 30;
            else if (beam[0] == '#')
                resistance = 90;
            else
                return "La viga está mal construida!";

            int equalsCount = 0;

            for (int i = 1; i < beam.Length; i++)
            {
                if (beam[i] == '=')
                {
                    equalsCount++;
                }
                else if (beam[i] == '*')
                {
                    equalsCount = equalsCount * 2;
                }
                else
                {
                    return "La viga está mal construida!";
                }
            }

            if (equalsCount <= resistance)
                return "La viga soporta el peso!";
            else
                return "La viga NO soporta el peso!";
        }
    }
}
