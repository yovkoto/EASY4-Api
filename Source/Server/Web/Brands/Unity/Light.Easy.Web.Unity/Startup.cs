namespace Light.Easy.Web.Unity
{
    using Light.Easy.Unity.Domain;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Light.Easy.Unity.ServiceLocator;
    using Light.Easy.Domain.Web;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env) : base(configuration, env)
        {
        }


        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<UnitySettings>(this.configuration.GetSection(nameof(UnitySettings)));

            this.ConfigureServicesBase(services);

            // this.ConfigureServicesBase(services, profileAssemblyMarkerTypes: typeof(BusinessLogic.Profiles.OrderDtoProfile));
            services.AddServices(); // Unity.ServiceLocator

            services.AddControllers();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // app.UseMiddleware<OsfRequestLoggingMiddleware>();

            this.ConfigureBase(app, env);
        }
    }
}
