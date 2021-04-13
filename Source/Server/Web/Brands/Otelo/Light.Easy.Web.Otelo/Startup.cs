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
    using Light.Easy.Web.Otelo.BusinessLogic.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.BusinessLogic;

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

            services.Configure<BlobStorageSettings>(this.configuration.GetSection(nameof(BlobStorageSettings)));
            services.AddTransient<IStorageService, StorageService>();

            services.AddScoped<IBrandContainerService, OteloBrandService>();
            services.AddSingleton<IBrandApiService, BrandApiService>();
            services.AddSingleton<IStoreWebService, StoreWebService>();
            services.AddSingleton<IPortfolioService, PortfolioService>();

            services.AddDbContext<BookingDbContext>(options => options.UseSqlServer(BookingDbContext.ContextKey));
            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            // services.AddScoped<IBookingService, BookingService>(); // TODO duplicated
            services.AddScoped<ICustomerService, CustomerService>();

            services.AddScoped<AuthTokenRepository>();

            services.AddScoped<IContractCancellationRepository, ContractCancellationRepository>();
            services.AddScoped<IContractCancellationService, ContractCancellationService>();

            services.AddSingleton<ICache, Cache>();

            // services.AddWebServices(this.configuration);
        }
    }
}
