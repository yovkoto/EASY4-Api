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
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Newtonsoft.Json;
    using StackExchange.Redis;
    using Light.Easy.Domain.Web.Extensions;
    using static Light.Easy.Domain.Shared.Configuration.EasyConfiguration;
    using Serilog;
    using MassTransit.MessageData;
    using MassTransit.Azure.ServiceBus.Core.Configurators;
    using Microsoft.Azure.ServiceBus.Primitives;
    using Microsoft.Identity.Client;
    using AutoMapper;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Domain.Common.Interfaces;
    using System.Reflection;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.IdentityModel.Tokens;
    using System.Text;
    using Microsoft.AspNetCore.Mvc.Authorization;
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Light.Easy.Domain.Security;
    using StackExchange.Redis.Extensions.Newtonsoft;
    using StackExchange.Redis.Extensions.Core.Configuration;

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
            IEnumerable<Type> stateMachines = null,
            params Type[] profileAssemblyMarkerTypes)
        {
            this.AddCache(services);

            services.AddAutoMapper(profileAssemblyMarkerTypes);

            services.AddAutoMapperProfile(Assembly.GetExecutingAssembly());

            if (ContainerContext.Current.Configuration.UseBus)
            {
                this.AddMessaging(services,
                    consumers,
                    stateMachines);
            }

            services.AddSingleton<ICache, Cache>();

            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(x =>
                {
                    x.RequireHttpsMetadata = false;
                    x.SaveToken = false;
                    x.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Constants.Security.JwtKey)),

                        // TODO SECURE IT MORE
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = false // else token has no expiration error
                    };
                });

            services.AddAuthorization(options =>
            {
                options.DefaultPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
            });

            services
                .AddControllers(options =>
                {
                    options.Filters.Add(new AuthorizeFilter());
                })
                .AddNewtonsoftJson(options =>
                {
                    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
                });

            if (this.env.IsDevelopment() || this.env.IsEnvironment("Test"))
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
                    Log.Logger.Information($"Configure bus for: {ContainerContext.Current.Configuration.AppKey}");

                    if (consumers != null)
                    {
                        consumers.ForEach(c => mt.AddConsumer(c));
                    }

                    if (stateMachines != null)
                    {
                        stateMachines.ForEach(c => mt.AddSagaStateMachine(c));
                    }

                    mt.AddBus(context => this.ConfigureBus(context, consumers));

                    mt.SetInMemorySagaRepositoryProvider();
                });

            services.AddMassTransitHostedService();
        }

        public void AddCache(IServiceCollection services)
        {
            Log.Logger.Information($"Confiugure cache for: {ContainerContext.Current.Configuration.AppKey}");

            services.AddStackExchangeRedisExtensions<NewtonsoftSerializer>((options) =>
            {
                var hosts = ContainerContext.Current.Configuration.Global.Cache.Connection.Url.Split(':');
                return new RedisConfiguration
                {
                    Password = ContainerContext.Current.Configuration.Global.Cache.Connection.Password,
                    Hosts = new RedisHost[]
                    {
                        new RedisHost
                        {
                            Host = hosts[0],
                            Port = int.Parse(hosts[1])
                        }
                    },
                    AbortOnConnectFail = true,
                    SyncTimeout = 3000,
                };
            });

            // services.AddStackExchangeRedisCache(options =>
            // {
            //     options.ConfigurationOptions = ConfigurationOptions.Parse(ContainerContext.Current.Configuration.Global.Cache.Connection.Url);
            //     options.ConfigurationOptions.AbortOnConnectFail = true;
            //     options.ConfigurationOptions.SyncTimeout = 3000;
            // });

            services.AddSingleton<ICache, Cache>();
        }

        private IBusControl ConfigureBus(IBusRegistrationContext context,
            IEnumerable<Type> consumers)
        {
            IMessageDataRepository messageDataRepository = new InMemoryMessageDataRepository();
            IBusControl bus = null;
            if (ContainerContext.Current.Configuration.Global.Bus.BrokerType == EBrokerType.Rabbit)
            {
                bus = Bus.Factory.CreateUsingRabbitMq(rmq =>
                {
                    rmq.UseMessageData(messageDataRepository);

                    rmq.Host(ContainerContext.Current.Configuration.Global.Bus.Connection.Url, host =>
                    {
                        host.Username(ContainerContext.Current.Configuration.Global.Bus.Connection.Username);
                        host.Password(ContainerContext.Current.Configuration.Global.Bus.Connection.Password);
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
            }
            else if (ContainerContext.Current.Configuration.Global.Bus.BrokerType == EBrokerType.AzureServiceBus)
            {
                bus = Bus.Factory.CreateUsingAzureServiceBus(cfg =>
                {
                    cfg.UseMessageData(messageDataRepository);

                    AzureActiveDirectoryTokenProvider.AuthenticationCallback authCallback = async (audience, authority, state) =>
                    {
                        IConfidentialClientApplication app = ConfidentialClientApplicationBuilder.Create(ContainerContext.Current.Configuration.Global.Bus.Connection.ClientId)
                                        .WithAuthority(authority)
                                        .WithClientSecret(ContainerContext.Current.Configuration.Global.Bus.Connection.ClientSecret)
                                        .Build();

                        var serviceBusAudience = new Uri("https://servicebus.azure.net");

                        var authResult = await app.AcquireTokenForClient(new string[] { $"{serviceBusAudience}/.default" }).ExecuteAsync();

                        return authResult.AccessToken;
                    };

                    var settings = new HostSettings
                    {
                        ServiceUri = new Uri(ContainerContext.Current.Configuration.Global.Bus.Connection.Url),
                        TokenProvider = TokenProvider.CreateAzureActiveDirectoryTokenProvider(authCallback, $"https://login.windows.net/{ContainerContext.Current.Configuration.Global.Bus.Connection.TenantId}")
                    };

                    cfg.Host(settings);

                    // cfg.UsePublishFilter(typeof(PublishAuthHeaderFilter<>), context);
                    // cfg.UseConsumeFilter(typeof(ConsumerAuthHeaderFilter<>), context);
                    cfg.UseHealthCheck(context);

                    if (consumers != null)
                    {
                        consumers.ForEach(consumer => cfg.ReceiveEndpoint(consumer.FullName, endpoint =>
                        {
                            endpoint.ConfigureConsumer(context, consumer);
                        }));
                    }

                    cfg.UseDelayedExchangeMessageScheduler();
                    cfg.UseInMemoryOutbox();
                    cfg.ConfigureEndpoints(context);
                });
            }

            if (bus == null)
            {
                throw new InvalidOperationException("Invalid broker type in configuration.");
            }

            // bus.Start(); // TODO if problems occure over time remove comment // else remove this entire row as its generating Warning that bus is already started.

            Log.Logger.Information($"Bus started for: {ContainerContext.Current.Configuration.AppKey}");
            return bus;
        }

        protected void ConfigureBase(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.Configure(app, env);
        }

        private void Configure(IApplicationBuilder app,
            IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseExceptionMiddleware();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseRouting();

            if (env.IsDevelopment() || env.IsEnvironment("Test"))
            {
                app.SetupSwaggerUi(this.configuration);
            }

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }

        /// <summary>
        /// Will get some basic settings from the gateway/router
        /// </summary>
        private void InitContainer()
        {
            if (ContainerContext.Current == null)
            {
                var section = this.configuration.GetSection(EasyConfiguration.Key);

                var config = section.Get<EasyConfiguration>();

                ContainerContext.Current = new ContainerContext(config);

                Log.Logger.Information($"Init container: {config.AppKey}");

                if (config.AppKey != Constants.Containers.Gateway && config.UseGateway)
                {
                    var res = NetHelper.Run(new NetRequest()
                    {
                        Url = NetPath.Combine(config.Gateway.Url, "configuration/containers/", config.AppKey),
                        Headers = new Dictionary<string, string>() {
                                { Constants.Security.Authorization, "Bearer " + EasyPrincipal.GetToken(EasyPrincipal.GetSystem()) }
                            }
                    }
                    );

                    if (res.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        config.Global = JsonConvert.DeserializeObject<ContainerConfiguration>(res.Raw);
                    }
                }
            }
        }
    }
}
