namespace Light.Easy.Domain.Infrastructure
{
    using Light.Easy.Domain.Shared;
    using Light.Easy.Domain.Shared.Configuration;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Utils;
    using MassTransit;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using static Light.Easy.Domain.Shared.Configuration.EasyConfiguration;

    public class EasyStartupBase
    {
        public IConfiguration Configuration { get; protected set; }

        public EasyStartupBase(IConfiguration configuration)
        {
            this.Configuration = configuration;

            this.InitContainer();
        }

        // This method gets called by the runtime. Use this method to add services to the container.
        protected void ConfigureServicesBase(IServiceCollection services,
            IEnumerable<Type> consumers = null)
        {
            this.AddMessaging(services, consumers);

            services.AddControllers();
        }

        public IServiceCollection AddMessaging(IServiceCollection services,
             IEnumerable<Type> consumers)
        {
            services
                .AddMassTransit(mt =>
                {
                    if (consumers != null)
                        consumers.ForEach(c => mt.AddConsumer(c));

                    mt.AddBus(context => ConfigureBus(context, consumers));
                });

            services.AddMassTransitHostedService();

            return services;
        }

        static IBusControl ConfigureBus(IBusRegistrationContext context,
            IEnumerable<Type> consumers)
        {
            var bus = Bus.Factory.CreateUsingRabbitMq(rmq =>
            {
                rmq.Host(ContainerContext.Current.Configuration.Global.Bus.connection.url, host =>
                {
                    host.Username(ContainerContext.Current.Configuration.Global.Bus.connection.username);
                    host.Password(ContainerContext.Current.Configuration.Global.Bus.connection.password);
                });

                rmq.UseHealthCheck(context);

                if (consumers != null)
                    consumers.ForEach(consumer => rmq.ReceiveEndpoint(consumer.FullName, endpoint =>
                    {
                        endpoint.ConfigureConsumer(context, consumer);
                    }));

                //rmq.ConfigureEndpoints(context);
            });

            bus.Start();

            return bus;
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        void Configure(IApplicationBuilder app,
            IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }

        protected void ConfigureBase(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.Configure(app, env);
        }

        void InitContainer()
        {
            if (ContainerContext.Current == null)
            {
                var section = this.Configuration.GetSection(EasyConfiguration.Key);

                var config = section.Get<EasyConfiguration>();

                if (config.AppKey != Constants.Containers.Gateway)
                {
                    var res = NetHelper.Get(new NetRequest() { Url = NetPath.Combine(config.Gateway.Url, "configuration/containers") });

                    if (res.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        config.Global = JsonConvert.DeserializeObject<GlobalContainerConfiguration>(res.Raw);
                    }
                }

                ContainerContext.Current = new ContainerContext(config);
            }
        }
    }
}
