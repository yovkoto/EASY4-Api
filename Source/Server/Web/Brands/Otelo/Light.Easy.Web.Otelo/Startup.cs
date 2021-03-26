namespace Light.Easy.Web.Otelo
{
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Web;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Log.DataAccess;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.Messaging;
    using Light.Easy.Domain.Infrastructure;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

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
            this.ConfigureServicesBase(services, new List<Type> {
                typeof(PortfolioRequestConsumerInner),
                typeof(CustomerLoginConsumerInner)
            });

            //services.AddAutoMapperProfile(Assembly.GetExecutingAssembly());

            services.AddSingleton<IPortfolioService, PortfolioService>();

            services.AddScoped<IBrandContainerService, OteloBrandService>();
            services.AddSingleton<IBrandApiService, BrandApiService>();
            services.AddSingleton<IStoreWebService, StoreWebService>();
            services.AddSingleton<IPortfolioService, PortfolioService>();

            services.AddDbContext<BookingDbContext>(options => options.UseSqlServer(BookingDbContext.ContextKey));
            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IBookingService, BookingService>();

            services.AddSingleton<ICache, Cache>();

            services.AddWebServices(this.configuration);

<<<<<<< HEAD
            //Task.Run(async () =>
            //{
            //    var sp = services.BuildServiceProvider();
            //    var service = (ICache) sp.GetService(typeof(ICache));
            //    await (new BrandCache(service)).Init();
            //}).Wait();
=======
            Task.Run(async () =>
            {
                var sp = services.BuildServiceProvider();
                var service = (ICache)sp.GetService(typeof(ICache));
                await (new BrandCache(service)).Init();
            }).Wait();
>>>>>>> 26f294362ef0d35a8b5a2980a4043e6f2d4ee2d6
        }
    }
}
