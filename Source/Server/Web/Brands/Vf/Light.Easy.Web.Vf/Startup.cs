namespace Light.Easy.Web.Vf
{
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Store.Web;
    using Light.Easy.Vf.BusinessLogic.Abstractions;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Support.Abstractions;
    using Light.Easy.Web.Support.BusinessLogic.Helpers;
    using Light.Easy.Web.Support.BusinessLogic.Services;
    using Light.Easy.Web.Vf.BusinessLogic;
    using Light.Easy.Web.Vf.Domain.Model;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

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

            services
                .AddScoped<IVfService, VfService>()
                .AddSqlServerDb<BookingDbContext, BookingDbContext>()
                .AddScoped<IPortfolioService, PortfolioService>()
                .AddScoped<IStoreWebService, StoreWebService>()
                .AddScoped<IBrandContainerService, VfBrandService>()
                .AddScoped<IBrandApiService, BrandApiService>()
                .AddScoped<Cache.BusinessLogic.IDealerCache, Cache.BusinessLogic.DealerCache>()
                .AddScoped<IBookingService, BookingService>()
                .AddScoped<IDigitalSignArchiveRepository, DigitalSignArchiveRepository>()
                .AddScoped<IBookingRepository, BookingRepository>()
                .AddScoped<IOrderRepository, OrderRepository>()
                .AddScoped<IContractRepository, ContractRepository>()
                .AddScoped<IOptionRepository, OptionRepository>()
                .AddScoped<IContractRepository, ContractRepository>()
                .AddScoped<ICustomerRepository, CustomerRepository>()
                .AddScoped<IOrderConfigRepository, OrderConfigRepository>()
                .AddScoped<IPaymentRepository, PaymentRepository>()
                .AddScoped<IOrderHistoryRepository, OrderHistoryRepository>()
                .AddScoped<IContractCancellationRepository, ContractCancellationRepository>()
                .AddScoped<AuthTokenRepository>();

            services.AddScoped<ITmBaseService, TrnManagerService>()
                    .AddScoped<TrnManagerHelper>()
                    .AddScoped<TmBaseService>()
                    .AddScoped<IAccountRepository, AccountRepository>()
                    .AddSqlServerDb<AmDbContext, AmDbContext>();
        }
    }
}
