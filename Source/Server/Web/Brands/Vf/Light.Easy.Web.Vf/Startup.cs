namespace Light.Easy.Web.Vf
{
    using Booking.BusinessLogic;
    using Booking.DataAccess;
    using Booking.DataAccess.Abstractions;
    using Brand.BusinessLogic;
    using Domain.Model;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Store.Web;
    using Light.Easy.Vf.BusinessLogic.Abstractions;
    using Light.Easy.Web.Vf.BusinessLogic;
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
        }
    }
}
