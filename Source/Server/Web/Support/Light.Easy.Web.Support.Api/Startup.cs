namespace Light.Easy.Web.Support.Api
{
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Web.Support.Abstractions;
    using Light.Easy.Web.Support.BusinessLogic.Helpers;
    using Light.Easy.Web.Support.BusinessLogic.Services;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.OpenApi.Models;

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
                .AddHttpClient()
                .AddHttpContextAccessor()
                .AddTransient<BearerTokenHandler>()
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
                .AddScoped<ITmDataService, TmDataService>() //TODO: Deprecate
                .AddScoped<IBrandApiService, BrandApiService>()
                .AddScoped<IBrandApiService, BrandApiService>()
                .AddScoped<ISettingsAggregatorService, SettingsAggregatorService>();

            services.AddSwaggerGen(o =>
            {
                o.SwaggerDoc("v1", new OpenApiInfo { Title = "Support API", Version = "v1" });

                o.AddServer(new OpenApiServer { Url = "/support" });
            });

            TrnManagerServiceClient.InjectDependencies(services);
        }
    }
}
