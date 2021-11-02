namespace Light.Easy.Domain.Web
{
    using Light.Easy.Domain.Web.Utils.ConfigMap;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Hosting;
    using Serilog;
    using System;
    using System.Reflection;

    public class ProgramBase
    {
        public static void MainBase(string[] args)
        {
            try
            {
                CreateHostBuilder(args).Build().Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application start-up failed");
            }
            finally
            {
                Log.CloseAndFlush();
            }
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
                            .AddJsonFile(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "appsettings.Overrides.json"), optional: true, reloadOnChange: true)
                            .AddUserSecrets(Assembly.GetEntryAssembly().FullName);
                    }
                    else
                    {
                        config
                            .SetBasePath(hostingContext.HostingEnvironment.ContentRootPath)
                            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                            .AddJsonFile($"appsettings.{hostingContext.HostingEnvironment.EnvironmentName}.json", optional: true, reloadOnChange: true)
                            .AddJsonFile("./shared/appsettings.Shared.json", optional: true, reloadOnChange: true)
                            .AddJsonFile(ConfigMapFileProvider.FromRelativePath("Data"), "appsettings.Overrides.json", optional: true, reloadOnChange: true)
                            //.AddJsonFile($"{hostingContext.HostingEnvironment.ContentRootPath}/Data/appsettings.Overrides.json", optional: true, reloadOnChange: true)
                            .AddEnvironmentVariables();
                    }
                })
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup(Assembly.GetEntryAssembly().FullName);
                })
                //.ConfigureAppConfiguration((hostingContext, config) =>
                //{
                //    config.SetBasePath(Directory.GetCurrentDirectory());
                //    config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                //    config.AddJsonFile($"appsettings.{hostingContext.HostingEnvironment.EnvironmentName}.json", optional: true, reloadOnChange: true);

                //    if (hostingContext.HostingEnvironment.IsDevelopment())
                //    {
                //        config.AddUserSecrets<Program>();
                //    }

                //    config.AddEnvironmentVariables();
                //})
                .UseSerilog((ctx, config) =>
                {
                    config.ReadFrom.Configuration(ctx.Configuration);
                });
    }
}
