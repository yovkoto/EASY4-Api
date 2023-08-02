namespace Light.Easy.Web.Vf
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Web;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Vf.BusinessLogic;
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
            this.ConfigureServicesBase(services);

            services.AddScoped<IPortfolioService, PortfolioService>();
            services.AddScoped<IBrandContainerService, VfBrandService>();
            services.AddScoped<IStoreWebService, StoreWebService>();
            services.AddScoped<Easy.Vf.BusinessLogic.Abstractions.ICustomerService, CustomerService>();
        }
    }
}
