namespace Light.Easy.Maps.Api
{
    using Light.Easy.Domain.Web;
    using Light.Easy.Maps.BusinessLogic;
    using Light.Easy.Maps.BusinessLogic.Abstractions;
    using Light.Easy.Maps.Domain;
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
            this.ConfigureServicesBase(services);
            services
                .Configure<MapsSettings>(this.configuration.GetSection(nameof(MapsSettings)))
                .AddScoped<IGeocodeService, GeocodeService>()
                .AddScoped<IAutocompleteService, AutocompleteService>()
                .AddScoped<IPlaceSearchService, PlaceSearchService>()
                .AddScoped<IPlaceDetailsService, PlaceDetailsService>();

            //services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            /*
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
            */
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }
    }
}
