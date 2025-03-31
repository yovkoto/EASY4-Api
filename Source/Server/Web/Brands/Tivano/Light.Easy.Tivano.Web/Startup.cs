namespace Light.Easy.Tivano.Web
{
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Fibre.BusinessLogic.Clients;
    using Light.Easy.Fibre.BusinessLogic.Profiles;
    using Light.Easy.Store.Web;
    using Light.Easy.Tivano.BusinessLogic;
    using Light.Easy.Tivano.BusinessLogic.Abstractions;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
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
            this.ConfigureServicesBase(services, profileAssemblyMarkerTypes: typeof(OrderProfile));

            services.AddScoped<IBrandContainerService, TivanoBrandServiceClient>();

            services.AddScoped<IBrandApiService, BrandApiService>();
            services.AddScoped<IStoreWebService, StoreWebService>();
            services.AddScoped<IBookingService, BookingService>();
            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IOrderHistoryRepository, OrderHistoryRepository>();
            services.AddScoped<IContractRepository, ContractRepository>();
            services.AddScoped<IOptionRepository, OptionRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IOrderConfigRepository, OrderConfigRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>()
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
