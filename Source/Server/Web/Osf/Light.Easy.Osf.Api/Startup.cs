namespace Light.Easy.Osf.Api
{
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
            var section = this.configuration.GetSection($"{EContainerNames.Osf}:{this.env.EnvironmentName}:{nameof(OsfSettings)}");
            if (section.Exists())
            {
                services.Configure<OsfSettings>(section);
            }
            else
            {
                services.Configure<OsfSettings>(this.configuration.GetSection(nameof(OsfSettings)));
            }
            this.ConfigureServicesBase(services, profileAssemblyMarkerTypes: typeof(BusinessLogic.Profiles.OrderDtoProfile));

            services.AddScoped<ILigService, LigService>()
                    //.AddScoped<ISessionService, SessionService>()
                    .AddScoped<ICustomerSearchService, CustomerSearchService>()
                    .AddScoped<IInstalledBaseService, InstalledBaseService>()
                    .AddScoped<IPCatService, PCatService>()
                    .AddScoped<IOrderService, OrderService>()
                    //.AddScoped<IHttpHelperService, HttpHelperService>()
                    .AddScoped<IContractSummaryService, ContractSummaryService>()
                    .AddScoped<IBundleService, BundleService>()
                    .AddScoped<IPcatExService, PcatExService>();

            services.AddControllers().AddXmlDataContractSerializerFormatters();
            services.AddControllers()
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
            if (requestMessage.RequestUri.Host.StartsWith("83.169."))
            {
                return true;
            }
            return sslErrors == SslPolicyErrors.None;
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseMiddleware<OsfRequestLoggingMiddleware>();
            this.ConfigureBase(app, env);
        }
    }
}
