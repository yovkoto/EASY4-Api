namespace Light.Easy.Domain.Web
{
    using System;
    using System.Reflection;
    using Azure.Identity;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Utils.ConfigMap;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Hosting;
    using Sentry;
    using Serilog;
    using Serilog.Events;

    public class ProgramBase
    {
        public static void MainBase(string[] args)
        {
            Log.Logger = new LoggerConfiguration()
              .MinimumLevel.Debug()
              .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
              .Enrich.FromLogContext()
              .WriteTo.Console()
              .CreateLogger();
            try
            {
                CreateHostBuilder(args).Build().Run();
            }
            catch (Exception ex)
            {
#if DEBUG
                if (System.Diagnostics.Debugger.IsAttached)
                {
                    System.Diagnostics.Debugger.Break();
                }
#endif
                Log.Fatal(ex, "Application start-up failed: " + DateTime.Now.ToString());
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        public static IHostBuilder CreateHostBuilder(string[] args)
        {
            IWebHostBuilder webHostBuilder = null;

            var host = Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration((hostingContext, config) =>
                {
                    string sharedPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "appsettings.Shared.json");

                    if (hostingContext.HostingEnvironment.IsDevelopment())
                    {
                        config

                            // .SetBasePath(env.ContentRootPath) // dont set the base path if we want to have *.json in parent directories
                            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                            .AddJsonFile($"appsettings.{hostingContext.HostingEnvironment.EnvironmentName}.json", optional: true, reloadOnChange: true)
                            .AddJsonFile(sharedPath, optional: true, reloadOnChange: true)
                            .AddUserSecrets(Assembly.GetEntryAssembly(), true, true);
                    }
                    else
                    {
                        config
                            .SetBasePath(hostingContext.HostingEnvironment.ContentRootPath)
                            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                            .AddJsonFile($"appsettings.{hostingContext.HostingEnvironment.EnvironmentName}.json", optional: true, reloadOnChange: true)
                            .AddJsonFile("./shared/appsettings.Shared.json", optional: true, reloadOnChange: true)
                            .AddJsonFile(ConfigMapFileProvider.FromRelativePath("Data"), "appsettings.Overrides.json", optional: true, reloadOnChange: true)
                            .AddEnvironmentVariables();
                    }

                    var cfgBuilder = config.Build();

                    var defAzureCredOpts = new DefaultAzureCredentialOptions();

                    //if (!hostingContext.HostingEnvironment.IsDevelopment())
                    //{
                    //    defAzureCredOpts.ManagedIdentityClientId = cfgBuilder["AzureADManagedIdentityClientId"];
                    //}

                    if (!hostingContext.HostingEnvironment.IsDevelopment() || true) // TODO remove
                    {
                        config.AddAzureKeyVault(
                             new Uri($"https://{cfgBuilder["KeyVault:Name"]}.vault.azure.net/"),
                             new DefaultAzureCredential(defAzureCredOpts));
                    }
                })
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder
                        .UseStartup(Assembly.GetEntryAssembly().FullName);

                    webBuilder.ConfigureAppConfiguration((hostingContext, config) =>
                    {
                        if (hostingContext.HostingEnvironment.IsProduction())
                        {
                            var settings = config.Build();

                            SentryOptions sentryOptions = new();

                            settings.GetSection(nameof(Sentry)).Bind(sentryOptions);

                            // 2024-05-23 sm: if dsn empty => no sentry
                            if (sentryOptions != null && !string.IsNullOrEmpty(sentryOptions.Dsn))
                            {
                                webBuilder.UseSentry(options =>
                                {
                                    /*
                                    options.SetBeforeSend((sentryEvent, hint) =>
                                    {
                                        var ex = sentryEvent.Exception;
                                        if (ex != null && ex.GetType() == typeof(EasyException))
                                        {
                                            return null; // Don't send this event to Sentry
                                        }

                                        return sentryEvent;
                                    });

                                    // 2024-04-29 sm: exclude our own exceptions.
                                    options.SetBeforeSendTransaction((sentryTransaction, hint) =>
                                    {
                                        // Modify the transaction
                                        if (sentryTransaction.Operation.Equals("http.server"))
                                        {
                                            return null; // Drop the transaction by returning null
                                        }

                                        return sentryTransaction;
                                    });
                                    */

                                    options.AddExceptionFilter(new ExceptionTypeFilter<EasyException>());
                                });

                                //// 2024-04-29 sm: exclude our own exceptions.
                                // SentrySdk.Init(options =>
                                // {
                                // });
                            }
                        }
                    });
                })
                .UseSerilog(
                    (ctx, config) =>
                {
                    config.ReadFrom.Configuration(ctx.Configuration)
                        .Enrich.WithProperty("EnvName", Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"))
                        .Enrich.WithProperty("Application", Assembly.GetEntryAssembly().FullName);
                }, preserveStaticLogger: true);

            return host;
        }
    }
}
