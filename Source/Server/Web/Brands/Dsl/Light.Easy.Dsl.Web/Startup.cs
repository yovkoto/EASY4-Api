namespace Light.Easy.Dsl.Web
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Web;
    using Light.Easy.Dsl.BusinessLogic;
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
    using Light.Easy.Dsl.BusinessLogic.Profiles;
    using Light.Easy.Dsl.Domain;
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
            services.Configure<DslSettings>(this.configuration.GetSection(nameof(DslSettings)));

            this.ConfigureServicesBase(services, profileAssemblyMarkerTypes: typeof(AvailabilityProfile));

            services.AddScoped<IAvailabilityService, DslService>();
            services.AddScoped<IBrandContainerService, DslBrandService>();
            services.AddScoped<BusinessLogic.Abstractions.ICustomerService, CustomerService>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }
    }
}
