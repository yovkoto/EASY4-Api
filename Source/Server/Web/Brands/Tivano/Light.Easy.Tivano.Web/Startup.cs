namespace Light.Easy.Tivano.Web
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Cable.BusinessLogic.Profiles;
    using Light.Easy.Domain.Web;
    using Light.Easy.Store.Web;
    using Light.Easy.Tivano.BusinessLogic;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env)
            : base(configuration, env)
        {
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }

        public void ConfigureServices(IServiceCollection services)
        {
            this.ConfigureServicesBase(services, profileAssemblyMarkerTypes: typeof(OrderProfile));

            services.AddScoped<IBrandContainerService, TivanoBrandService>();

            // services.AddScoped<ITivanoService, TivanoBrandService>();
            services.AddScoped<IBrandApiService, BrandApiService>();
            services.AddScoped<IStoreWebService, StoreWebService>();

        }
    }
}
