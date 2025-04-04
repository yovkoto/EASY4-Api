namespace Light.Easy.Gateway.Api
{
    using System;
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Bridge.Abstractions;
    using Light.Easy.Bridge.BusinessLogic;
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.AuthPolicies;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Fraud.Abstractions;
    using Light.Easy.Fraud.BusinessLogic;
    using Light.Easy.Fraud.Domain.Mongo;
    using Light.Easy.Gateway.Abstractions;
    using Light.Easy.Gateway.Api.Hubs;
    using Light.Easy.Gateway.Api.Messaging.Sagas;
    using Light.Easy.Gateway.BusinessLogic;
    using Light.Easy.Gateway.Domain.ElasticSearch;
    using Light.Easy.Shop.Abstractions;
    using Light.Easy.Shop.BusinessLogic;
    using Light.Easy.Shop.DataAccess;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Support.Abstractions;
    using Light.Easy.Web.Support.BusinessLogic.Helpers;
    using Light.Easy.Web.Support.BusinessLogic.Services;
    using Light.Easy.Web.Vf.BusinessLogic;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using MongoDB.Bson.Serialization;
    using Nest;
    using static Light.Easy.Domain.Common.Constants;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Support.Abstractions;
    using Light.Easy.Web.Support.BusinessLogic.Services;
    using Light.Easy.Web.Support.BusinessLogic.Helpers;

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

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapHub<PortalHub>("/hubs/portal").RequireCors("AllowAllOrigins");
            });

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapHub<DefConHub>("/hubs/defcon").RequireCors("AllowAllOrigins");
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
                .AddScoped<IFraudService, FraudService>()
                .AddSingleton<BsonClassMap<CustomerPassword>, CustomerPasswordMap>()
                .AddScoped<IContractManager, ContractManagerService>()
                .AddScoped<IOrderConfigRepository, OrderConfigRepository>()
                .AddScoped<IOrderHistoryRepository, OrderHistoryRepository>()
                .AddScoped<IPaymentRepository, PaymentRepository>()
                .AddScoped<IBookingService, BookingService>()
                .AddScoped<IBridgeApiService, BridgeApiService>()
                .AddScoped<IBrandApiService, BrandApiService>()
                .AddScoped<IBridgeService, BridgeService>()
                .AddScoped<IProductService, ProductService>()
                .AddScoped<IOrderService, OrderService>()
                .AddScoped<IProductRepository, ProductRepository>()
                .AddScoped<IOrderProductRepository, OrderProductRepository>()
                .AddScoped<IContractManager, ContractManagerService>()
                .AddScoped<ICmSupportCache, CmSupportCache>()
                //.AddScoped<ISecurityHelper, SecurityHelper>()
                .AddScoped<Shop.Abstractions.IOrderRepository, Shop.DataAccess.OrderRepository>()
                .AddScoped<Vf.BusinessLogic.Abstractions.ICustomerService, CustomerService>()
                .AddScoped<IDigitalSignArchiveRepository, DigitalSignArchiveRepository>()
                .AddSingleton<IAuthorizationHandler, SmsSenderAuthorizationHandler>()
                .AddSingleton<IEmailService>(sp =>
                {
                    var configuration = sp.GetRequiredService<IConfiguration>();
                    var emailSettings = configuration.GetSection("EmailSettings");
                    return new EmailService(
                        emailSettings["Host"],
                        int.Parse(emailSettings["Port"]),
                        emailSettings["FromAddress"],
                        emailSettings["Username"],
                        emailSettings["Password"]);
                })
                .AddSingleton<IElasticClient>(sp =>
                {
                    ElasticsearchSettings elasticsearchSettings =
                        this.configuration.GetSection("Elasticsearch").Get<ElasticsearchSettings>();

                    ConnectionSettings settings = new ConnectionSettings(new Uri(elasticsearchSettings.Uri))
                        .DefaultIndex(KibanaIndexPatterns.Logstatsh)
                        .ServerCertificateValidationCallback((sender, certificate, chain, sslPolicyErrors) => true)
                        .BasicAuthentication(elasticsearchSettings.Username, elasticsearchSettings.Password);
                    return new ElasticClient(settings);
                })
                .AddSignalR(x => x.EnableDetailedErrors = true);

            services.AddScoped<ITmBaseService, TrnManagerService>()
                    .AddScoped<TrnManagerHelper>()
                    .AddScoped<TmBaseService>()
                    .AddScoped<IAccountRepository, AccountRepository>()
                    .AddSqlServerDb<AmDbContext, AmDbContext>();

            //Console.WriteLine($"Sys token: {EasyPrincipal.GetToken(EasyPrincipal.GetSystem())}");
        }
    }
}
