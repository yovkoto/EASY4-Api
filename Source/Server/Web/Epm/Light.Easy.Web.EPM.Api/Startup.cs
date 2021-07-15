namespace Light.Easy.Web.EPM.Api
{
    using Light.Easy.Domain.Data.DTO.Base;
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
    using System;
    using System.Collections.Generic;
    using System.Reflection;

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
            this.ConfigureServicesBase(services, new List<Type>
            {
            });

            services
                .AddSqlServerDb<EpmDbContext, EpmDbContext>()
                .AddScoped<IOsfService, OsfService>()
                .AddScoped<IOsfRepository, OsfRepository>()
                .AddAutoMapperProfile(typeof(IDeletableEntity).GetTypeInfo().Assembly)
                .AddScoped<IProductService, ProductService>()
                .AddScoped<IProductRepository, ProductRepository>()
                .AddScoped<IHardwareService, HardwareService>()
                .AddScoped<IOptionService, OptionService>()
                .AddScoped<IHardwareRepository, HardwareRepository>()
                .AddScoped<IOptionRepository, OptionRepository>()
                .AddScoped<IBrandRepository, BrandRepository>()
                .AddScoped<IBrandService, BrandService>();
        }
    }
}
