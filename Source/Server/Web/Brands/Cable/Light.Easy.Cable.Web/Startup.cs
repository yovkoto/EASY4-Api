namespace Light.Easy.Cable.Web
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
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
            this.ConfigureServicesBase(services, profileAssemblyMarkerTypes: typeof(OrderProfile));

            //services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddScoped<IPortfolioService, PortfolioService>()

            .AddScoped<ICableService, CableBrandService>()
            .AddScoped<IBrandContainerService, CableBrandService>()

            .AddScoped<IBrandApiService, BrandApiService>()
            .AddScoped<IStoreWebService, StoreWebService>()

            .AddScoped<CableCache, CableCache>()

            .AddSqlServerDb<BookingDbContext, BookingDbContext>()
            .AddScoped<IBookingRepository, BookingRepository>()
            .AddScoped<IOrderRepository, OrderRepository>()
            .AddScoped<IMnpRepository, MnpRepository>()
            .AddScoped<IPaymentRepository, PaymentRepository>()

            .AddScoped<IBookingService, BookingService>()
            .AddScoped<IBookingRepository, BookingRepository>()
            .AddScoped<IOrderRepository, OrderRepository>()
            .AddScoped<IContractRepository, ContractRepository>()
            .AddScoped<IOptionRepository, OptionRepository>()
            .AddScoped<ICustomerRepository, CustomerRepository>();
        }
    }
}
