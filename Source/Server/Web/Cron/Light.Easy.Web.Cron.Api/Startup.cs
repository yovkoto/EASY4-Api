namespace Light.Easy.Web.Cron.Api
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Cron.BusinessLogic;
    using Light.Easy.Cron.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Web;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.BusinessLogic;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.BusinessLogic;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env) : base(configuration, env)
        {
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }

        public void ConfigureServices(IServiceCollection services)
        {
            this.ConfigureServicesBase(services);

            // TODO: add services here

            services
                //    .AddSqlServerDb<EpmDbContext, EpmDbContext>()
                //    .AddAutoMapperProfile(typeof(IDeletableEntity).GetTypeInfo().Assembly)
                //    .AddScoped<IOsfService, OsfService>()
                //    .AddScoped<IProductService, ProductService>()
                //    .AddScoped<IHardwareService, HardwareService>()
                //    .AddScoped<IOptionService, OptionService>()
                //    .AddScoped<IBrandService, BrandService>()
                //    .AddScoped<IOsfRepository, OsfRepository>()
                //    .AddScoped<IProductRepository, ProductRepository>()
                //    .AddScoped<IHardwareRepository, HardwareRepository>()

                .AddScoped<ICronService, CronService>()
                .AddScoped<IBrandApiService, BrandApiService>();
               
                
        }
    }
}
