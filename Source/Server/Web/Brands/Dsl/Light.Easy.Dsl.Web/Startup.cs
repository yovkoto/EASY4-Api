namespace Light.Easy.Dsl.Web
{
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web;
    using Light.Easy.Dsl.BusinessLogic;
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
    using Light.Easy.Store.Web;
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

        public void ConfigureServices(IServiceCollection services)
        {
            // this.ConfigureServicesBase(services, profileAssemblyMarkerTypes: typeof(AvailabilityProfile));
            this.ConfigureServicesBase(services);

            services
                .AddScoped<EasyProcessService, EasyProcessService>()
                .AddScoped<IDslService, DslService>()
                .AddScoped<IBrandApiService, BrandApiService>()
                .AddScoped<IStoreWebService, StoreWebService>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }
    }
}
