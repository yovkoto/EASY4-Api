namespace Light.Easy.Web.Support.Api
{
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Support.Abstractions;
    using Light.Easy.Web.Support.BusinessLogic.Helpers;
    using Light.Easy.Web.Support.BusinessLogic.Services;
    using Light.Easy.Web.Support.Domain.Config;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Mvc;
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
            var configuration = services.BuildServiceProvider().GetRequiredService<IConfiguration>();
            this.ConfigureServicesBase(services);

            services
                .AddSqlServerDb<BookingDbContext, BookingDbContext>()
                .AddSqlServerDb<AmDbContext, AmDbContext>()
                .AddScoped<IBookingRepository, BookingRepository>()
                .AddScoped<IOrderRepository, OrderRepository>()
                .AddScoped<ICustomerRepository, CustomerRepository>()
                .AddScoped<IContractRepository, ContractRepository>()
                .AddScoped<IPaymentRepository, PaymentRepository>()
                .AddScoped<IOrderConfigRepository, OrderConfigRepository>()
                .AddScoped<IOrderHistoryRepository, OrderHistoryRepository>()
                .AddScoped<IOptionRepository, OptionRepository>()
                .AddScoped<IDigitalSignArchiveRepository, DigitalSignArchiveRepository>()
                .AddScoped<IBookingService, BookingService>()
                .AddScoped<ITmDataService, TmDataService>()
                .AddScoped<IBrandApiService, BrandApiService>()
                .AddScoped<IAccountRepository, AccountRepository>()
                .Configure<TransactionManagerSettings>(configuration.GetSection("TransactionManager:Connection"))
                .AddScoped<ConfigHelper>()
                .AddScoped<ITmBaseService, TrnManagerService>()
                .AddTransient<TrnManagerHelper>();
        }
    }
}
