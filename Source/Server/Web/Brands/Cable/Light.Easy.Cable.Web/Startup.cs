namespace Light.Easy.Cable.Web
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Web.Messaging;
    using Light.Easy.Domain.Web;
    using Light.Easy.Store.Web;
    using Light.Easy.Cable.BusinessLogic;
    using Light.Easy.Cable.BusinessLogic.Profiles;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Domain.Web.Extensions;
    using Microsoft.AspNetCore.Http;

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
                typeof(AvailabilityCableRequestConsumer)
            },
            definitions: new[]
            {
                (typeof(CableCacheCleanConsumer), typeof(CableCacheCleanConsumerDefinition))
            },
            profileAssemblyMarkerTypes: typeof(AvailabilityProfile));

            //services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddScoped<IPortfolioService, PortfolioService>();

            services.AddScoped<ICableService, CableBrandService>();
            services.AddScoped<IBrandContainerService, CableBrandService>();

            services.AddScoped<IBrandApiService, BrandApiService>();
            services.AddScoped<IStoreWebService, StoreWebService>();

            services.AddSqlServerDb<BookingDbContext, BookingDbContext>();
            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();

            services.AddScoped<IBookingService, BookingService>();
            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IContractRepository, ContractRepository>();
            services.AddScoped<IOptionRepository, OptionRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
        }
    }
}
