namespace Light.Easy.Web.Store
{
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Store.BusinessLogic;
    using Light.Easy.Store.DataAccess.Abstractions;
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
            this.ConfigureServicesBase(services);

            // services.AddAutoMapperProfile(Assembly.GetExecutingAssembly());
            services.AddAutoMapper(typeof(AutoMapperProfile));

            services.AddSqlServerDb<BookingDbContext, BookingDbContext>();

            services.AddScoped<IStoreService, StoreService>();
            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IBookingService, BookingService>();
            services.AddScoped<IOrderConfigRepository, OrderConfigRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();

            services.AddScoped<IOptionRepository, OptionRepository>();
            services.AddScoped<IContractRepository, ContractRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IOrderHistoryRepository, OrderHistoryRepository>();
            services.AddScoped<IDigitalSignArchiveRepository, DigitalSignArchiveRepository>();

            services.AddScoped<ITmBaseService, TrnManagerService>()
                    .AddScoped<TrnManagerHelper>()
                    .AddScoped<TmBaseService>()
                    .AddScoped<IAccountRepository, AccountRepository>()
                    .AddScoped<IBrandApiService, BrandApiService>()
                    .AddSqlServerDb<AmDbContext, AmDbContext>();
        }
    }
}
