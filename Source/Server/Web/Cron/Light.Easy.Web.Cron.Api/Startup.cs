namespace Light.Easy.Web.Cron.Api
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Cache.BusinessLogic;
    using Light.Easy.Cron.BusinessLogic;
    using Light.Easy.Cron.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Domain.Web;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.BusinessLogic;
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

            services

                // .AddSqlServerDb<EpmDbContext, EpmDbContext>()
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
                .AddScoped<IBrandApiService, BrandApiService>()
                .AddScoped<IMongoService, MongoService>()
                .AddScoped<IMonitoringService, MonitoringService>()
                .AddScoped<IDealerCache, DealerCache>();
        }
    }
}
