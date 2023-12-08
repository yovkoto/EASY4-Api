namespace Light.Easy.Web.Otelo
{
    using Core.Storage.Azure.BusinessLogic;
    using Light.Easy.Booking.BusinessLogic;
    using Booking.DataAccess;
    using Booking.DataAccess.Abstractions;
    using Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Store.Web;
    using BusinessLogic;
    using BusinessLogic.Abstractions;
    using Domain.Model;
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
            ConfigureBase(app, env);
        }

        public void ConfigureServices(IServiceCollection services)
        {
            ConfigureServicesBase(services);

            services.Configure<StaticOteloGlobal>(configuration.GetSection(nameof(StaticOteloGlobal)));

            services.AddScoped<IStorageService, StorageService>();
            services.AddScoped<IPortfolioService, PortfolioService>();
            services.AddScoped<IBrandContainerService, OteloBrandService>();

            services.AddScoped<IBrandApiService, BrandApiService>();
            services.AddScoped<IStoreWebService, StoreWebService>();
            services.AddScoped<IPortfolioService, PortfolioService>();

            services.AddSqlServerDb<BookingDbContext, BookingDbContext>();
            services.AddScoped<IOptionRepository, OptionRepository>();
            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IOrderHistoryRepository, OrderHistoryRepository>();
            services.AddScoped<IContractRepository, ContractRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IBookingService, BookingService>();
            services.AddScoped<ILegacyService, LegacyService>();
            services.AddScoped<IOrderConfigRepository, OrderConfigRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<AuthTokenRepository>();
            services.AddScoped<BrandCache, BrandCache>();
            services.AddScoped<BusinessLogic.Abstractions.ICustomerService, CustomerService>();

            services.AddScoped<IContractCancellationRepository, ContractCancellationRepository>();
            services.AddScoped<IContractCancellationService, ContractCancellationService>();
        }
    }
}