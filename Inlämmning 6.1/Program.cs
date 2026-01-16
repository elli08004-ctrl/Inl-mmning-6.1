using System;
namespace uppg_6._1
{
    class Program
    {
        static int addera (int tal1, int tal2, int tal3)
        {
            return tal1 + tal2 + tal3;
        }

        static void Main (string[] args)
        {
            Console.WriteLine("Vilka tal vill du addera? Skriv in de tre talen på olika rader.");
            int T1 = int.Parse(Console.ReadLine());
            int T2 = int.Parse(Console.ReadLine());
            int T3 = int.Parse(Console.ReadLine());
            
            Console.WriteLine($"Summan av talen är {addera(T1, T2, T3)}");

        }
    }
}

