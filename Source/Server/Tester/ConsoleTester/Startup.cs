namespace ConsoleTester
{
    using ConsoleTester.Tests;
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.Extensions;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env) : base(configuration, env)
        {
        }

        public void ConfigureServices(IServiceCollection services)
        {
            this.ConfigureServicesBase(services, profileAssemblyMarkerTypes: new System.Type[] { typeof(AutoMapperProfile), typeof(Light.Easy.Web.Otelo.BusinessLogic.AutoMapperProfile) });

            services.AddSqlServerDb<BookingDbContext, BookingDbContext>();

            services.AddScoped<IContractRepository, ContractRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IOptionRepository, OptionRepository>();
            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IBookingService, BookingService>();


            services.AddScoped<OteloTester>();
            services.AddScoped<WebLogTester>();
            services.AddScoped<CableTester>();
            services.AddScoped<StorageTester>();
            services.AddScoped<QueueCleanerService>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
            Program.serviceProvider = app.ApplicationServices;
        }
    }
}
