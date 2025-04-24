namespace Light.Easy.Osf.Api
{
    using System.Net.Http;
    using System.Net.Security;
    using System.Security.Cryptography.X509Certificates;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Cache.BusinessLogic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Osf.Api.Middlewares;
    using Light.Easy.Osf.BusinessLogic;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.DataAccess;
    using Light.Easy.Osf.DataAccess.Abstractions;
    using Light.Easy.Osf.Domain.Settings;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.BusinessLogic;
    using Light.Easy.Web.Log.DataAccess;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;

    public class Startup : EasyStartupBase
    {
        private readonly IWebHostEnvironment env;

        public Startup(IConfiguration configuration, IWebHostEnvironment env)
            : base(configuration, env)
        {
            this.env = env;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            this.ConfigureServicesBase(services, profileAssemblyMarkerTypes: typeof(BusinessLogic.Profiles.OrderDtoProfile));

            services.AddSqlServerDb<OsfDbContext, OsfDbContext>()
                    .AddSqlServerDb<LogDbContext, LogDbContext>()
                    .AddScoped<IContractSummaryRepository, ContractSummaryRepository>()
                    .AddScoped<ILigService, LigService>()
                    .AddScoped<ICustomerSearchService, CustomerSearchService>()
                    .AddScoped<IInstalledBaseService, InstalledBaseService>()
                    .AddScoped<IPCatService, PCatService>()
                    .AddScoped<IContractSummaryService, ContractSummaryService>()
                    .AddScoped<IBundleService, BundleService>()
                    .AddScoped<IPcatExService, PcatExService>()
                    .AddScoped<IOsfCustomerService, OsfCustomerService>()
                    .AddScoped<IOsfBasketService, OsfBasketService>()
                    .AddScoped<IAddressService, AddressService>()
                    .AddScoped<IVVLService, VVLService>()
                    .AddScoped<ILeadService, LeadService>()
                    .AddScoped<IServicePinService, ServicePinService>()
                    .AddScoped<IBrandApiService, BrandApiService>()
                    .AddScoped<ITippService, TippService>()
                    .AddScoped<IDealerCache, DealerCache>()
                    .AddScoped<ILeadService, LeadService>()
                    .AddScoped<ILeadRepository, LeadRepository>()
                    .AddScoped<IMonitoringRepository, MonitoringRepository>()
                    .AddScoped<IMonitoringService, MonitoringService>();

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
                    ServerCertificateCustomValidationCallback = EasyStartupBase.ServerCertificateCustomValidation
                });

            services.AddHttpClient<ISessionService, SessionService>()
                .ConfigurePrimaryHttpMessageHandler(sp => new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = EasyStartupBase.ServerCertificateCustomValidation
                });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IOptionsMonitor<OsfSettings> osfSettingsMonitor, ILogger<IOptionsMonitor<OsfSettings>> logger, ICache cache)
        {
            osfSettingsMonitor.OnChange((vals) =>
            {
                logger.LogInformation($"OsfSettings config changed: {vals}");
                cache.RemoveAsync($"{EContainerNames.osf}:{EOsfCasheType.AwsAuthToken}");
            });

            cache.RemoveAsync($"{EContainerNames.osf}:{EOsfCasheType.AwsAuthToken}");

            app.UseMiddleware<OsfRequestLoggingMiddleware>();

            this.ConfigureBase(app, env);
        }
    }
}
