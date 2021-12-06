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
    using MassTransit.Saga;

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
                    typeof(AvailabilityCableRequestConsumer),
                    typeof(SendOrderDocumentsConsumer)
                },
                definitions: new[]
                {
                    (typeof(CableCacheCleanConsumer), typeof(CableCacheCleanConsumerDefinition))
                },
                profileAssemblyMarkerTypes: typeof(OrderProfile),
                stateMachines: new Type[] { typeof(OrderStateMachine) });

            //services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddScoped<IPortfolioService, PortfolioService>()

            .AddScoped<ICableService, CableBrandService>()
            .AddScoped<IBrandContainerService, CableBrandService>()

            .AddScoped<IBrandApiService, BrandApiService>()
            .AddScoped<IStoreWebService, StoreWebService>()

            .AddSqlServerDb<BookingDbContext, BookingDbContext>()
            .AddScoped<IBookingRepository, BookingRepository>()
            .AddScoped<IOrderRepository, OrderRepository>()

            .AddScoped<IBookingService, BookingService>()
            .AddScoped<IBookingRepository, BookingRepository>()
            .AddScoped<IOrderRepository, OrderRepository>()
            .AddScoped<IContractRepository, ContractRepository>()
            .AddScoped<IOptionRepository, OptionRepository>()
            .AddScoped<ICustomerRepository, CustomerRepository>()
            .AddSingleton<ISagaRepository<OrderState>, InMemorySagaRepository<OrderState>>();
        }
    }
}
