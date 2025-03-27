namespace Light.Easy.Cable.Web
{
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Cable.BusinessLogic;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Web.Messaging.Consumers;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Messaging.Services;
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Support.Abstractions;
    using Light.Easy.Web.Support.BusinessLogic.Helpers;
    using Light.Easy.Web.Support.BusinessLogic.Services;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using static Light.Easy.Domain.Common.Constants;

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

            services.AddScoped<IPortfolioService, PortfolioService>()
                .AddScoped<ICableService, CableBrandService>()
                .AddScoped<IBrandContainerService, CableBrandService>()
                .AddScoped<IBrandApiService, BrandApiService>()
                .AddScoped<IStoreWebService, StoreWebService>()
                .AddScoped<CableCache, CableCache>()
                .AddScoped<IBookingService, BookingService>()
                .AddScoped<IBookingRepository, BookingRepository>()
                .AddScoped<IOrderRepository, OrderRepository>()
                .AddScoped<IOrderRepository, OrderRepository>()
                .AddScoped<IContractRepository, ContractRepository>()
                .AddScoped<IOptionRepository, OptionRepository>()
                .AddScoped<ICustomerRepository, CustomerRepository>()
                .AddScoped<IOrderHistoryRepository, OrderHistoryRepository>()
                .AddScoped<IOrderRepository, OrderRepository>()
                .AddScoped<IOrderConfigRepository, OrderConfigRepository>()
                .AddScoped<IPaymentRepository, PaymentRepository>()
                .AddScoped<IAvailabilityService, AvailabilityService>()
                .AddScoped<IDigitalSignArchiveRepository, DigitalSignArchiveRepository>()
                .AddSqlServerDb<BookingDbContext, BookingDbContext>();

            services.AddScoped<ITmBaseService, TrnManagerService>()
                    .AddScoped<TrnManagerHelper>()
                    .AddScoped<TmBaseService>()
                    .AddScoped<IAccountRepository, AccountRepository>()
                    .AddSqlServerDb<AmDbContext, AmDbContext>();
        }
    }
}
