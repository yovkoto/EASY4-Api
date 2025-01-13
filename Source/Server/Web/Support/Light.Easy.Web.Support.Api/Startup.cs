namespace Light.Easy.Web.Support.Api
{
    using System.Reflection;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Domain.Web;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Web.Support.BusinessLogic;
    using Light.Easy.Web.Support.Abstractions;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.BusinessLogic;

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
                .AddSqlServerDb<BookingDbContext, BookingDbContext>()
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
                .AddScoped<ITmDataService, TmDataService>();
        }
    }
}
