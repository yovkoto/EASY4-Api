<<<<<<< HEAD
namespace Light.Easy.Web.EPM.Api
=======
<<<<<<< HEAD:Source/Server/Light.Easy.Web.Gateway/Program.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Light.Easy.Web.Gateway
=======
namespace Light.Easy.Web.EPM.Api
>>>>>>> sample-saga:Source/Server/Light.Easy.Web.EPM.Api/Program.cs
>>>>>>> sample-saga
{
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Hosting;

    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                    webBuilder.UseStartup<Startup>());
    }
}
