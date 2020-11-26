using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Light.Easy.Web.Extensions;
using Light.Easy.Web.Middleware;
using Microsoft.EntityFrameworkCore;
using Light.Easy.Store.DataAccess.Abstractions;
using Light.Easy.Store.DataAccess;
using Light.Easy.Store.BusinessLogic;
using System.Reflection;
using AutoMapper;
using Light.Easy.Core.Web.Mvc;

namespace Light.Easy.Web.EPM.Api
{
    public class Startup
    {
        private readonly IWebHostEnvironment env;

        public Startup(IConfiguration configuration,
            IWebHostEnvironment env)
        {
            this.Configuration = configuration;
            this.env = env;

            var configBuilder = new ConfigurationBuilder()
                .SetBasePath(env.ContentRootPath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true, reloadOnChange: true);


        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();

            if (this.env.IsDevelopment())
            {
                services.SwaggerSetup(this.Configuration);
            }

            //services.AddDbContext<StoreDbContext>();

            services
                .AddScoped<StoreDbContext>(sp =>
                {
                    StoreDbContext db = new StoreDbContext(this.Configuration);
                    //db.Database.EnsureCreated();
                    return db;
                })
                .AddScoped<IProductService, ProductService>()
                .AddScoped<IProductRepository, ProductRepository>()
                .AddScoped<IHardwareService, HardwareService>()
                .AddScoped<IOptionService, OptionService>()
                .AddScoped<IHardwareRepository, HardwareRepository>()
                .AddScoped<IOptionRepository, OptionRepository>()
                .AddScoped<IBrandRepository, BrandRepository>()
                .AddScoped<IBrandService, BrandService>();

            services.AddCors();
            services.AddControllers()
                .AddJsonOptions(opt =>
                {
                    opt.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
                    opt.JsonSerializerOptions.IgnoreNullValues = true;
                })
                .AddApplicationPart(Assembly.GetAssembly(typeof(EasyBaseController)));

            // Auto Mapper Configurations
            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new Maps());
            });
            IMapper mapper = mapperConfig.CreateMapper();
            services.AddSingleton(mapper);

            services.AddHttpContextAccessor();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app
                .UseMiddleware<RequestLoggingMiddleware>() // log each request
                .UseMiddleware<ExceptionMiddleware>(); // log error


            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
