namespace Light.Trustlight.Web.Log
{
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Hosting;
    using System;
    using System.Reflection;

    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
             Host.CreateDefaultBuilder(args)
                 .ConfigureAppConfiguration((hostingContext, config) =>
                 {
                     if (hostingContext.HostingEnvironment.IsDevelopment())
                     {
                         config
                             // .SetBasePath(env.ContentRootPath) // dont set the base path if we want to have *.json in parent directories
                             .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                             .AddJsonFile(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "appsettings.Shared.json"), optional: true, reloadOnChange: true)
                             .AddJsonFile($"appsettings.{hostingContext.HostingEnvironment.EnvironmentName}.json", optional: true, reloadOnChange: true)
                             .AddEnvironmentVariables()
                             .AddUserSecrets(Assembly.GetEntryAssembly().FullName);
                     }
                     else
                     {
                         config
                             .SetBasePath(hostingContext.HostingEnvironment.ContentRootPath)
                             .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                             .AddJsonFile($"appsettings.{hostingContext.HostingEnvironment.EnvironmentName}.json", optional: true, reloadOnChange: true)
                             .AddJsonFile("./shared/appsettings.Shared.json", optional: true, reloadOnChange: true)
                             .AddJsonFile("./Data/appsettings.Overrides.json", optional: true, reloadOnChange: true)
                             .AddEnvironmentVariables();
                     }
                 })
                 .ConfigureWebHostDefaults(webBuilder =>
                 {
                     webBuilder.UseStartup<Startup>();
                 });
    }
}
