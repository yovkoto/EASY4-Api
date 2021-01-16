using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Hosting;
using Light.Easy.Domain.Shared.Context;
using Light.Easy.Domain.Shared.Configuration;
using Light.Easy.Domain.Shared;
using Light.Easy.Domain.Shared.Utils;
using Newtonsoft.Json;
using MassTransit;

namespace Light.Easy.Domain.Infrastructure
{
    public class EasyStartupBase
    {
        public IConfiguration configuration { get; protected set; }

        public EasyStartupBase(IConfiguration configuration)  
        {
            this.configuration = configuration;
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
                    if(consumers != null)
                        consumers.ForEach(c => mt.AddConsumer(c));

                    mt.AddBus(context => Bus.Factory.CreateUsingRabbitMq(rmq => ConfigureBus(context, consumers)));
                });

            // Core registrations
            //services.AddScoped<IHostedService, MassTransitConsoleHostedService>();

            services.AddMassTransitHostedService();

            return services;
        }

        static IBusControl ConfigureBus(IBusRegistrationContext context,
            IEnumerable<Type> consumers)
        {
            var bus = Bus.Factory.CreateUsingRabbitMq(rmq =>
            {
                rmq.Host("localhost", host =>
                {
                    host.Username("guest");
                    host.Password("guest");
                });

                rmq.UseHealthCheck(context);

                if(consumers != null)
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
            this.ConfigureContainer();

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
            this.Configure(app ,env);
        }

        void ConfigureContainer() {
            if (ContainerContext.Current == null) {
                var section = this.configuration.GetSection(EasyConfiguration.Key);
                
                var config = section.Get<EasyConfiguration>();

                if (config.AppKey != Constants.Containers.Gateway) {
                    var res = NetHelper.Get(new NetRequest() { Url = NetPath.Combine(config.Gateway.Url, "configuration/containers") });
                    if(res.StatusCode == System.Net.HttpStatusCode.OK) {
                        config.Containers = JsonConvert.DeserializeObject<List<EasyContainer>>(res.Raw);
                    }
                }

                ContainerContext.Current = new ContainerContext(config);
            }
        }
    }
}
