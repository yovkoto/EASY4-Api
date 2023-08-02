namespace Light.Easy.Gateway.Api
{
    using System;
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Bridge.Abstractions;
    using Light.Easy.Bridge.BusinessLogic;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.AuthPolicies;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Gateway.Api.Hubs;
    using Light.Easy.Gateway.Api.Messaging.Sagas;
    using Light.Easy.Shop.Abstractions;
    using Light.Easy.Shop.BusinessLogic;
    using Light.Easy.Shop.DataAccess;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using MongoDB.Bson.Serialization;

    public class Startup : EasyStartupBase
    {
        public Startup(
            IConfiguration configuration,
            IWebHostEnvironment env)
            : base(configuration, env)
        {
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);

            app.UseCors("AllowAllOrigins");

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapHub<PortalHub>("/hubs/portal");
            });

            app.UseEndpoints(builder =>
            {
                builder.MapHub<DefConHub>("/hubs/defcon").RequireCors("CorsPolicy");
            });
        }

        public void ConfigureServices(IServiceCollection services)
        {
            this.ConfigureServicesBase(services);

            services
                .AddSingleton<BsonClassMap<ValidateAddressesState>, ValidateAddressesStateClassMap>()
                .AddSqlServerDb<BookingDbContext, BookingDbContext>()
                .AddSqlServerDb<ShopDbContext, ShopDbContext>()
                .AddScoped<IBookingRepository, BookingRepository>()
                .AddScoped<Booking.DataAccess.Abstractions.IOrderRepository, Booking.DataAccess.OrderRepository>()
                .AddScoped<IContractRepository, ContractRepository>()
                .AddScoped<IOptionRepository, OptionRepository>()
                .AddScoped<ICustomerRepository, CustomerRepository>()
                .AddScoped<IContractManager, ContractManagerService>()
                .AddScoped<IOrderConfigRepository, OrderConfigRepository>()
                .AddScoped<IPaymentRepository, PaymentRepository>()
#if DEBUG
                .AddScoped<IBookingService, BookingService>()
#else
                .AddScoped<IBookingService, BookingService>()
#endif
                .AddScoped<IBridgeApiService, BridgeApiService>()
                .AddScoped<IBrandApiService, BrandApiService>()
                .AddScoped<IBridgeService, BridgeService>()
                .AddScoped<IProductService, ProductService>()
                .AddScoped<IOrderService, OrderService>()
                .AddScoped<IProductRepository, ProductRepository>()
                .AddScoped<IOrderProductRepository, OrderProductRepository>()
                .AddScoped<IContractManager, ContractManagerService>()
                .AddScoped<ICmSupportCache, CmSupportCache>()
                .AddScoped<ICache, Cache>()
                .AddScoped<Shop.Abstractions.IOrderRepository, Shop.DataAccess.OrderRepository>()
                .AddSingleton<IAuthorizationHandler, SmsSenderAuthorizationHandler>()
                .AddSingleton<IMongoService, MongoService>();

            services.AddSignalR();

            services.AddCors(options =>
            {
                options.AddPolicy(
                    "AllowAllOrigins",
                    builder =>
                    {
                        builder
                            .AllowAnyHeader()
                            .AllowAnyMethod()
                            .SetIsOriginAllowed((host) => true)
                            .AllowCredentials();
                    });
            });

            Console.WriteLine($"Sys token: {EasyPrincipal.GetToken(EasyPrincipal.GetSystem())}");

            Console.WriteLine($"999-99 token: {EasyPrincipal.GetToken(EasyPrincipal.ForDemo())}");

            Console.WriteLine($"sms token: {EasyPrincipal.GetToken(EasyPrincipal.ForDemo("temo", new System.Collections.Generic.List<string>() { "SmsSender" }))}");
        }
    }
}
