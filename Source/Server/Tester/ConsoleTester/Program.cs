using Light.Easy.Domain.Shared.Configuration;
using Light.Easy.Domain.Shared.Context;
using System;

namespace ConsoleTester
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Press enter to step in");
            Console.ReadLine();
            (new OteloTester()).Run();
        }
    }
}
