namespace Light.Easy.Tests.Portal
{
    using Light.Easy.Tests.Portal.Configuration;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using OpenQA.Selenium;
    using OpenQA.Selenium.Chrome;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Reflection;
    using System.Text;

    public static class Program
    {
        internal static bool IsInitialized { get; private set; }

        internal static ServiceProvider ServicesProvider { get; private set; }

        /// <summary>
        /// Static method for creation of IWebDriver
        /// </summary>
        internal static void Init()
        {
            if (!IsInitialized)
            {
                ServiceCollection services = new ServiceCollection();
                ConfigureServices(services);
                IsInitialized = true;
            }
        }

        private static void ConfigureServices(ServiceCollection services)
        {
            string envName = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");
            IConfigurationBuilder configBuilder = new ConfigurationBuilder()
             .SetBasePath(Directory.GetParent(AppContext.BaseDirectory).FullName)
             .AddJsonFile("appsettings.json", false, true)
             .AddJsonFile($"appsettings.{envName}.json", true, true)
             .AddEnvironmentVariables();

            if (envName == "Development")
            {
                configBuilder = configBuilder.AddUserSecrets(Assembly.GetEntryAssembly(), true, true);
            }

            IConfiguration configuration = configBuilder.Build();
            //TestOptions opts = new TestOptions();
            //configuration.GetSection(nameof(TestOptions)).Bind(opts);

            services.Configure<TestOptions>(options => configuration.GetSection(nameof(TestOptions)).Bind(options));
            
            ChromeOptions options = new ChromeOptions();
            // options.AddArgument("--no-sandbox");
            // options.AddArgument("--headless"); //!!!should be enabled for Jenkins
            // options.AddArgument("--disable-dev-shm-usage"); //!!!should be enabled for Jenkins
            // options.AddArgument("--window-size=1920x1080"); //!!!should be enabled for Jenkins
            options.AddArgument("start-maximized");
            IWebDriver webDriver = new ChromeDriver(options);
            services.AddSingleton(webDriver);
            ServicesProvider = services.BuildServiceProvider();
        }

        internal static void Dispose() 
        {
            if (IsInitialized)
            {
                var webDriver = ServicesProvider.GetRequiredService<IWebDriver>();
                webDriver.Quit();
                webDriver.Dispose();
                ServicesProvider.Dispose();
                IsInitialized = false;
            }
        }
    }
}
