namespace Light.Easy.Srg.Web;

using Light.Easy.Booking.DataAccess;
using Light.Easy.Booking.DataAccess.Abstractions;
using Light.Easy.Brand.Abstractions;
using Light.Easy.Brand.BusinessLogic;
using Light.Easy.Domain.Shared.Models.Auth;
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
using NPOI.OpenXml4Net.OPC;
using System.IO;
using System;
using Light.Easy.Srg.Domain.Classes.Configuration;

public class Startup : EasyStartupBase
{
    public Startup(IConfiguration configuration, IWebHostEnvironment env)
        : base(configuration, env)
    {
    }

    private SRGConfiguration ReadOwnConfigSection()
    {
        var result = new SRGConfiguration();
        const string configSectionPath = "Easy:SRG";

        try
        {
            result = configuration.GetSection(configSectionPath).Get<SRGConfiguration>();

            if (result == null)
            {
                Serilog.Log.Error($"Config reading failure: {configSectionPath} => Didn't load config, section is null - will use default (all disabled)");
            }
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, $"Config reading failure: {configSectionPath} => Exception occurred while attempting to load config, will use default (all disabled)");
        }

        return result;
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        ConfigureBase(app, env);

        HubProvider.OnConfigure(app);

        var ownConfig = ReadOwnConfigSection();
        HubProvider.ApplyConfig(ownConfig);
    }

    public void ConfigureServices(IServiceCollection services)
    {
        this.ConfigureServicesBase(services /*, profileAssemblyMarkerTypes: typeof(OrderProfile)*/);

        services.AddScoped<ISrgService, SrgService>();

        services.AddScoped<IE3SRBClient, E3SRBClient>();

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

        HubProvider.OnConfigureServices(services);
    }
}
