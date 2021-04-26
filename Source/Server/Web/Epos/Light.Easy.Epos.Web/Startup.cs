namespace Light.Easy.Epos.Web
{
    using Light.Easy.Domain.Web;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env) : base(configuration, env)
        {
        }

        public void ConfigureServices(IServiceCollection services)
        {
            // services.Configure<EposSettings>(this.configuration.GetSection(nameof(EposSettings))); // TODO 

            this.ConfigureServicesBase(services);

            // services.AddScoped<IEposClientService, EposClientService>(); // TODO 
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }
    }
}
