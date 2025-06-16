namespace Light.Easy.Srg.Web;

using Light.Easy.Booking.DataAccess;
using Light.Easy.Booking.DataAccess.Abstractions;
using Light.Easy.Brand.Abstractions;
using Light.Easy.Brand.BusinessLogic;
using Light.Easy.Domain.Web;
using Light.Easy.Domain.Web.Extensions;
using Light.Easy.Srg.BusinessLogic;
using Light.Easy.Srg.BusinessLogic.Abstractions;
using Light.Easy.Srg.BusinessLogic.Clients;
using Light.Easy.Srg.Web.Hubs;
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

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        ConfigureBase(app, env);

        var webApp = (ApplicationBuilder)app;

        MasterHubDispatcher.Register<PeshoHub, PeshoHubWrapper>(webApp, "/peshoHub");
        MasterHubDispatcher.Register<GoshoHub, GoshoHubWrapper>(webApp, "/goshoHub");
    }

    public void ConfigureServices(IServiceCollection services)
    {
        this.ConfigureServicesBase(services /*, profileAssemblyMarkerTypes: typeof(OrderProfile)*/);

        services.AddScoped<ISrgService, SrgService>();

        services.AddScoped<IBrandContainerService, SampleExternalServiceClient>();

        services.AddScoped<IBrandApiService, BrandApiService>();
        services.AddScoped<IStoreWebService, StoreWebService>();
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

        services.AddSignalR();

        services.AddSingleton<PeshoHubWrapper>();
        services.AddSingleton<GoshoHubWrapper>();
    }
}
