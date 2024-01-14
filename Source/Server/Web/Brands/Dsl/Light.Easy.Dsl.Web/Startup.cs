namespace Light.Easy.Dsl.Web
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web;
    using Light.Easy.Dsl.BusinessLogic;
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
    using Light.Easy.Dsl.Web.Messaging.Consumers;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using MongoDB.Bson.Serialization;
    using static Light.Easy.Domain.Common.Constants;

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
                .AddScoped<IDslService, DslService>()
                .AddScoped<IBrandApiService, BrandApiService>()
                .AddScoped<IStoreWebService, StoreWebService>();

            // todo: (2024-01-13) sm: move to global 
            if (!BsonClassMap.IsClassMapRegistered(typeof(OperationContext)))
            {
                BsonClassMap.RegisterClassMap<OperationContext>(cm =>
                {
                    cm.AutoMap();
                    cm.SetDiscriminator("OperationContext");
                });
            }

            if (!BsonClassMap.IsClassMapRegistered(typeof(ProcessDTO)))
            {
                BsonClassMap.RegisterClassMap<ProcessDTO>(cm =>
                {
                    cm.AutoMap();
                    cm.SetDiscriminator("ProcessDTO");
                });
            }

            if (!BsonClassMap.IsClassMapRegistered(typeof(AvailabilityRequest)))
            {
                BsonClassMap.RegisterClassMap<AvailabilityRequest>(cm =>
                {
                    cm.AutoMap();
                    cm.SetDiscriminator("AvailabilityRequest");
                });
            }
        }
    }
}
