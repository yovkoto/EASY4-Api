namespace Light.Easy.Osf.Api
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Web;
    using Light.Easy.Osf.Api.Middlewares;
    using Light.Easy.Osf.BusinessLogic;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common.Filters;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using System.Net.Http;
    using System.Net.Security;
    using System.Security.Authentication;
    using System.Security.Cryptography.X509Certificates;

    public class Startup : EasyStartupBase
    {
        private readonly IWebHostEnvironment env;
        public Startup(IConfiguration configuration, IWebHostEnvironment env) : base(configuration, env)
        {
            this.env = env;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            this.ConfigureServicesBase(services, profileAssemblyMarkerTypes: typeof(BusinessLogic.Profiles.OrderDtoProfile));

            services.AddScoped<ILigService, LigService>()
                    .AddScoped<ICustomerSearchService, CustomerSearchService>()
                    .AddScoped<IInstalledBaseService, InstalledBaseService>()
                    .AddScoped<IPCatService, PCatService>()
                    .AddScoped<IOrderService, OrderService>()
                    .AddScoped<IContractSummaryService, ContractSummaryService>()
                    .AddScoped<IBundleService, BundleService>()
                    .AddScoped<IPcatExService, PcatExService>();

            services.Configure<OsfSettings>(this.configuration.GetSection(nameof(OsfSettings)));

            services.AddControllers()
                    .AddXmlDataContractSerializerFormatters()
                    .ConfigureApiBehaviorOptions(options =>
                    {
                        options.SuppressModelStateInvalidFilter = true;
                    });

            services.AddHttpClient<IHttpHelperService, HttpHelperService>()
            .ConfigurePrimaryHttpMessageHandler(sp => new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = ServerCertificateCustomValidation
            });

            services.AddHttpClient<ISessionService, SessionService>()
            .ConfigurePrimaryHttpMessageHandler(sp => new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = ServerCertificateCustomValidation
            });
        }

        private static bool ServerCertificateCustomValidation(HttpRequestMessage requestMessage, X509Certificate2 certificate, X509Chain chain, SslPolicyErrors sslErrors)
        {
            if (requestMessage.RequestUri.Host.StartsWith("83.169.")
                || requestMessage.RequestUri.Host.Contains("auth.eu-central-1.amazoncognito.com"))
            {
                return true;
            }
            return sslErrors == SslPolicyErrors.None;
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IOptionsMonitor<OsfSettings> osfSettingsMonitor, ILoggerFactory loggerFactory, ICache cache)
        {
            osfSettingsMonitor.OnChange((vals) =>
            {
                // TODO fires multiple times but this is not an issue for now
                loggerFactory
                .CreateLogger<IOptionsMonitor<OsfSettings>>()
                .LogInformation($"OsfSettings config changed: {vals}");
                cache.RemoveAsync($"{EContainerNames.Osf}:{ECashType.awsAuthToken}");
            });
            app.UseMiddleware<OsfRequestLoggingMiddleware>();
            this.ConfigureBase(app, env);
        }
    }
}
