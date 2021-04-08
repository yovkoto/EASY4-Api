namespace Light.Easy.Osf.Api
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Web;
    using Light.Easy.Osf.Api.Middlewares;
    using Light.Easy.Osf.BusinessLogic;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env) : base(configuration, env)
        {
        }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<OsfSettings>(this.configuration.GetSection(nameof(OsfSettings)));
            this.ConfigureServicesBase(services, profileAssemblyMarkerTypes: typeof(BusinessLogic.Profiles.OrderDtoProfile));

            services.AddScoped<ILigService, LigService>()
                    .AddScoped<ISessionService, SessionService>()
                    .AddScoped<ICustomerSearchService, CustomerSearchService>()
                    .AddScoped<IInstalledBaseService, InstalledBaseService>()
                    .AddScoped<IJsonDataService, JsonDataService>()
                    .AddScoped<IOrderService, OrderService>()
                    .AddScoped<IHttpHelperService, HttpHelperService>()
                    .AddSingleton<ICache, Cache.Redis.Cache>();

            services.AddControllers()
                .AddXmlDataContractSerializerFormatters();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseMiddleware<OsfRequestLoggingMiddleware>();

            this.ConfigureBase(app, env);
        }
    }
}
