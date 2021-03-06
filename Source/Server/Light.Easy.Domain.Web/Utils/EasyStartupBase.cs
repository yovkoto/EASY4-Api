namespace Light.Easy.Domain.Web
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Infrastructure;
    using Light.Easy.Domain.Messaging.Filters;
    using Light.Easy.Domain.Shared.Configuration;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Middleware;
    using MassTransit;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Caching.StackExchangeRedis;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Newtonsoft.Json;
    using StackExchange.Redis;
    using Light.Easy.Domain.Web.Extensions;
    using static Light.Easy.Domain.Shared.Configuration.EasyConfiguration;

    public class EasyStartupBase
    {
        protected readonly IConfiguration configuration;

        private readonly IWebHostEnvironment env;

        public EasyStartupBase(IConfiguration configuration, IWebHostEnvironment env)
        {
            this.configuration = configuration;
            this.env = env;
            this.InitContainer();
        }

        // This method gets called by the runtime. Use this method to add services to the container.
        protected void ConfigureServicesBase(IServiceCollection services,
            IEnumerable<Type> consumers = null,
            IEnumerable<Type> stateMachines = null)
        {
            //services.AddStackExchangeRedisCache(options =>
            //{
            //    Console.WriteLine($"Confiugure cache for: {ContainerContext.Current.Configuration.AppKey}");

            //    options.ConfigurationOptions =
            //           new ConfigurationOptions
            //           {
            //               AbortOnConnectFail = false,
            //               SyncTimeout = 3000,
            //               EndPoints = { { ContainerContext.Current.Configuration.Global.Cache.connection.url } },
            //           };
            //});

            this.AddCache(services);

            if (ContainerContext.Current.Configuration.UseBus)
            {
                this.AddMessaging(services,
                    consumers,
                    stateMachines);
            }

            services
                .AddControllers()
                .AddNewtonsoftJson(options =>
                    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
                 );

            if (env.IsDevelopment() || env.IsEnvironment("Test"))
            {
                services.AddSwaggerSetup(this.configuration);
            }
        }

        public void AddMessaging(IServiceCollection services,
             IEnumerable<Type> consumers,
             IEnumerable<Type> stateMachines)
        {
            services
                .AddMassTransit(mt =>
                {
                    Console.WriteLine($"Confiugure bus for: {ContainerContext.Current.Configuration.AppKey}");

                    if (consumers != null)
                    {
                        consumers.ForEach(c => mt.AddConsumer(c));
                    }

                    if (stateMachines != null)
                    {
                        stateMachines.ForEach(c => mt.AddSagaStateMachine(c));
                    }

                    mt.AddBus(context => ConfigureBus(context, consumers));

                    mt.SetInMemorySagaRepositoryProvider();
                });

            services.AddMassTransitHostedService();
        }

        public void AddCache(IServiceCollection services)
        {
            Console.WriteLine($"Confiugure cache for: {ContainerContext.Current.Configuration.AppKey}");

            var op = new ConfigurationOptions
            {
                AbortOnConnectFail = true,
                SyncTimeout = 3000,
                EndPoints = { { ContainerContext.Current.Configuration.Global.Cache.connection.url } },
            };

            services.AddStackExchangeRedisCache(options =>
            {
                options.ConfigurationOptions = op;
            });

            services.AddSingleton<ICache, Cache>();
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


                rmq.UsePublishFilter(typeof(PublishAuthHeaderFilter<>), context);
                rmq.UseConsumeFilter(typeof(ConsumerAuthHeaderFilter<>), context);
                rmq.UseHealthCheck(context);
                if (consumers != null)
                {
                    consumers.ForEach(consumer => rmq.ReceiveEndpoint(consumer.FullName, endpoint =>
                    {
                        endpoint.ConfigureConsumer(context, consumer);
                    }));
                }

                rmq.UseDelayedExchangeMessageScheduler();
                rmq.Lazy = true;
                rmq.UseInMemoryOutbox();
                rmq.ConfigureEndpoints(context);
            });

            Console.WriteLine("bus started for:" + ContainerContext.Current.Configuration.AppKey);

            bus.Start();
            return bus;
        }

        void Configure(IApplicationBuilder app,
            IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseExceptionMiddleware();
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthorization();

            if (env.IsDevelopment() || env.IsEnvironment("Test"))
            {
                app.SetupSwaggerUi(configuration);
            }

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
                var section = this.configuration.GetSection(EasyConfiguration.Key);
                var config = section.Get<EasyConfiguration>();
                ContainerContext.Current = new ContainerContext(config);

                Console.WriteLine("Init container:" + config.AppKey);

                if (config.AppKey != Constants.Containers.Gateway && config.UseGateway)
                {
                    var res = NetHelper.Run(new NetRequest() { Url = NetPath.Combine(config.Gateway.Url, "configuration/containers") });
                    
                    if (res.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        config.Global = JsonConvert.DeserializeObject<ContainerConfiguration>(res.Raw);
                    }
                }
            }
        }
    }
}
