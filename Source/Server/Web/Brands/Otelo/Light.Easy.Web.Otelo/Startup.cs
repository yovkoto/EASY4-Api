namespace Light.Easy.Web.Otelo
{
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Core.Storage.Azure.BusinessLogic;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.BusinessLogic.Abstractions;
    using Light.Easy.Web.Otelo.BusinessLogic.ConfigSettings;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Support.Abstractions;
    using Light.Easy.Web.Support.BusinessLogic.Helpers;
    using Light.Easy.Web.Support.BusinessLogic.Services;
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

            services.Configure<StaticOteloGlobal>(this.configuration.GetSection(nameof(StaticOteloGlobal)));

            // appsettings configs
            services.Configure<StaticOteloGlobalSettings>(this.configuration.GetSection("StaticOteloGlobal"));
            services.Configure<SwaggerSettings>(this.configuration.GetSection("Swagger"));
            services.Configure<SerilogSettings>(this.configuration.GetSection("Serilog"));
            services.Configure<EasySettings>(this.configuration.GetSection("Easy"));

            services.AddScoped<IStorageService, StorageService>();
            services.AddScoped<IPortfolioService, PortfolioService>();
            services.AddScoped<IBrandContainerService, OteloBrandService>();

            services.AddScoped<IBrandApiService, BrandApiService>();
            services.AddScoped<IStoreWebService, StoreWebService>();
            services.AddScoped<IPortfolioService, PortfolioService>();

            services.AddSqlServerDb<BookingDbContext, BookingDbContext>();
            services.AddScoped<IOptionRepository, OptionRepository>();
            services.AddScoped<IDigitalSignArchiveRepository, DigitalSignArchiveRepository>();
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

            TrnManagerServiceClient.InjectDependencies(services);

        }
    }
}