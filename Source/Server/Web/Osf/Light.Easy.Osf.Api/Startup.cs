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
    using StackExchange.Redis;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration) : base(configuration)
        {
        }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<OsfSettings>(this.Configuration.GetSection(nameof(OsfSettings)));
            this.ConfigureServicesBase(services);


            //services.AddSingleton(this.Configuration);

            services.AddServices(); // from .ServiceLocator

            services.AddControllers()
                .AddXmlDataContractSerializerFormatters();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);

            app.UseMiddleware<OsfRequestLoggingMiddleware>();
        }
    }
}
