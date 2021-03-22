namespace Light.Easy.Osf.Api
{
    using Light.Easy.Domain.Web;
    using Light.Easy.Osf.Api.Middlewares;
    using Light.Easy.Osf.Domain.Settings;
    using Light.Easy.Osf.ServiceLocator;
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

            services.AddServices();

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
