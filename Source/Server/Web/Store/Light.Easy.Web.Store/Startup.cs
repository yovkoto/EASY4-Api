namespace Light.Easy.Web.Store
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Web;
    using MassTransit.Saga;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.EntityFrameworkCore;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Store.DataAccess.Abstractions;
    using Light.Easy.Store.BusinessLogic;
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Web.Store.Messaging;
    using Light.Easy.Domain.Web.Extensions;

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
            this.ConfigureServicesBase(services, null, new List<Type>() { typeof(PortfolioStateMachine), typeof(AvailabilityStateMachine) });

            //services.AddAutoMapperProfile(Assembly.GetExecutingAssembly());
            services.AddAutoMapper(typeof(Light.Easy.Booking.BusinessLogic.AutoMapperProfile));

            services.AddSqlServerDb<BookingDbContext>();

            services.AddScoped<IStoreService, StoreService>();
            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IBookingService, BookingService>();

            services.AddScoped<IOptionRepository, OptionRepository>();
            services.AddScoped<IContractRepository, ContractRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();

            services.AddSingleton<ISagaRepository<PortfolioBusRequest>, InMemorySagaRepository<PortfolioBusRequest>>();
            services.AddSingleton<ISagaRepository<AvailabilityState>, InMemorySagaRepository<AvailabilityState>>();
        }
    }
}
