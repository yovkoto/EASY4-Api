namespace Light.Easy.Web.EPM.Api
{
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Infrastructure;
    using Light.Easy.Domain.Shared.Infrastructure;
    using Light.Easy.Store.BusinessLogic;
    using Light.Easy.Store.DataAccess;
    using Light.Easy.Store.DataAccess.Abstractions;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using System.Reflection;

    public class Startup
    {
        private readonly IWebHostEnvironment env;

        public Startup(IConfiguration configuration,
            IWebHostEnvironment env)
        {
            this.Configuration = configuration;
            this.env = env;

            //var configBuilder = new ConfigurationBuilder()
            //    .SetBasePath(env.ContentRootPath)
            //    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            //    .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true, reloadOnChange: true);
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            if (this.env.IsDevelopment())
            {
                services.AddSwaggerSetup(this.Configuration);
            }

            services
                .AddWebService<StoreDbContext>(this.Configuration)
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

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
            => app
                .UseWebBuilder(env);
    }
}
