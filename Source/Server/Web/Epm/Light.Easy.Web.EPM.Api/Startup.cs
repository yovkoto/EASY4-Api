namespace Light.Easy.Web.EPM.Api
{
    using System.Reflection;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.EPM.BusinessLogic;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Web.EPM.Abstractions;
    using Light.Easy.Web.EPM.BusinessLogic;
    using Light.Easy.Web.EPM.DataAccess;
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
                .AddSqlServerDb<EpmDbContext, EpmDbContext>()
                .AddAutoMapperProfile(typeof(IDeletableEntity).GetTypeInfo().Assembly)
                .AddScoped<IOsfService, OsfService>()
                .AddScoped<IProductService, ProductService>()
                .AddScoped<IHardwareService, HardwareService>()
                .AddScoped<IOptionService, OptionService>()
                .AddScoped<IBrandService, BrandService>()
                .AddScoped<IPropertyService, PropertyService>()
                .AddScoped<IOsfRepository, OsfRepository>()
                .AddScoped<IProductRepository, ProductRepository>()
                .AddScoped<IHardwareRepository, HardwareRepository>()
                .AddScoped<IOptionRepository, OptionRepository>()
                .AddScoped<IMongoService, MongoService>()
                .AddScoped<IBrandRepository, BrandRepository>()
                .AddScoped<IPropertyRepository, PropertyRepository>()
                .AddScoped<IProductPropertyRepository, ProductPropertyRepository>()
                .AddScoped<IBrandApiService, BrandApiService>()
                .AddScoped<IBlacklistService, BlacklistService>()
                .AddScoped<IBlacklistRepository, BlacklistRepository>()
                .AddScoped<IBusinessRvnRepository, BusinessRvnRepository>()
                .AddScoped<IBusinessRvnProductRepository, BusinessRvnProductRepository>()
                .AddScoped<IRvnService, RvnService>();
        }
    }
}
