namespace Light.Easy.Web.Otelo
{
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Infrastructure;
    using Light.Easy.Store.BusinessLogic;
    using Light.Easy.Store.DataAccess;
    using Light.Easy.Store.DataAccess.Abstractions;
    using Light.Easy.Web.Otelo.Messaging;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using System.Reflection;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration) : base(configuration)
        {
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services
                .AddWebService<StoreDbContext>(this.Configuration)
                .AddAutoMapperProfile(typeof(IDeletableEntity).GetTypeInfo().Assembly);

            //this.ConfigureServicesBase(services,
            //    typeof(PortfolioRequestConsumer)
            //);

            services.AddMessaging(
                this.Configuration, 
                default,
                (typeof(PortfolioRequestConsumer), typeof(PortfolioRequestConsumerDefinition)))
                .AddControllers();

            services.AddScoped<IBrandService, BrandService>();
            services.AddScoped<IBrandRepository, BrandRepository>();
        }
    }
}
