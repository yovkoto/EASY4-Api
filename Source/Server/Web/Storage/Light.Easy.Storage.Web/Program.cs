namespace Light.Easy.Storage.Web
{
    using Light.Easy.Domain.Web;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Hosting;
    using Serilog;

    public class Program : ProgramBase
    {
        public static void Main(string[] args)
        {
            MainBase(args);
        }
    }
}
