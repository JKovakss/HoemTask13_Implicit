namespace HomeTask13_Implicit
{
    using System;

    namespace TemperatureConversion
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                Celsius c = new Celsius(25);
                Kelvin k = c; 

                Console.WriteLine($"{c.Degree}°C = {k.Degree}K");
            }
        }

        class Kelvin
        {
            public double Degree { get; set; }

            public Kelvin(double degree)
            {
                Degree = degree;
            }
        }

        class Celsius
        {
            public double Degree { get; set; }

            public Celsius(double degree)
            {
                Degree = degree;
            }

            public static implicit operator Kelvin(Celsius c)
            {
                return new Kelvin(c.Degree + 273);
            }
        }
    }
}
