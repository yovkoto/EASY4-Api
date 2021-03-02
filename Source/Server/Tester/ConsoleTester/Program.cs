using Light.Easy.Domain.Shared.Configuration;
using Light.Easy.Domain.Shared.Context;
using Newtonsoft.Json;
using System;

namespace ConsoleTester
{
    class Program
    {
        static void Main(string[] args)
        {
            JsonConvert.DefaultSettings = () => new JsonSerializerSettings
            {
                //Formatting = Formatting.Indented,
                //TypeNameHandling = TypeNameHandling.Objects,
                NullValueHandling = NullValueHandling.Ignore
            };

            RunAgain:

            Console.WriteLine("Press enter to step in");
            Console.ReadLine();
            
            (new CableTester()).Run();

            //(new OteloTester()).Run();

            goto RunAgain;
        }
    }
}
