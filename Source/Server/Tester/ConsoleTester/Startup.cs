namespace ConsoleTester
{
    using ConsoleTester.Tests;
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Cable.BusinessLogic;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Store.Web;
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

        public void ConfigureServices(IServiceCollection services)
        {
            this.ConfigureServicesBase(services, profileAssemblyMarkerTypes: new System.Type[] { typeof(AutoMapperProfile), typeof(Light.Easy.Web.Otelo.BusinessLogic.AutoMapperProfile) });

            services.AddSqlServerDb<BookingDbContext, BookingDbContext>();

            services.AddScoped<IContractRepository, ContractRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IOptionRepository, OptionRepository>();
            services.AddScoped<IOrderConfigRepository, OrderConfigRepository>();
            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IBookingService, BookingService>();
            services.AddScoped<IBrandApiService, BrandApiService>();

            services.AddScoped<OteloTester>();
            services.AddScoped<WebLogTester>();

            services.AddScoped<IStoreWebService, StoreWebService>();
            services.AddScoped<ICableService, CableBrandService>();
            services.AddScoped<CableTester>();
            services.AddScoped<CacheTester>();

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
