namespace Light.Easy.Domain.Web
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Infrastructure;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Middleware;
    using MassTransit;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Newtonsoft.Json;
    using Light.Easy.Domain.Web.Extensions;
    using Serilog;
    using MassTransit.MessageData;
    using MassTransit.Azure.ServiceBus.Core.Configurators;
    using Microsoft.Azure.ServiceBus.Primitives;
    using Microsoft.Identity.Client;
    using System.Reflection;
    using Microsoft.IdentityModel.Tokens;
    using System.Text;
    using Microsoft.AspNetCore.Mvc.Authorization;
    using Light.Easy.Domain.Security;
    using StackExchange.Redis.Extensions.Newtonsoft;
    using StackExchange.Redis.Extensions.Core.Configuration;
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using MassTransit.Azure.Storage.MessageData;
    using Newtonsoft.Json.Serialization;
    using Light.Easy.Domain.Web.Mvc.Controllers;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Web.Utils;
    using Light.Easy.Connectivity.Domain.ContractManager;

    public class EasyStartupBase
    {
        protected IConfiguration configuration;
        private readonly IWebHostEnvironment env;

        public EasyStartupBase(IConfiguration configuration,
            IWebHostEnvironment env)
        {
            this.configuration = configuration;
            this.env = env;
        }

        protected void ConfigureServicesBase(IServiceCollection services,
            IEnumerable<Type> consumers = null,
            IEnumerable<Type> stateMachines = null,
            IEnumerable<(Type consumer, Type definition)> definitions = null,
            params Type[] profileAssemblyMarkerTypes)
        {
            IConfigurationBuilder cfgBuilder = null;

            if (this.env.IsDevelopment())
            {
                cfgBuilder = new ConfigurationBuilder()
                            // .SetBasePath(env.ContentRootPath) // dont set the base path if we want to have *.json in parent directories
                            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                            .AddJsonFile(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "appsettings.Shared.json"), optional: false, reloadOnChange: true);
            }
            else
            {
                cfgBuilder = new ConfigurationBuilder()
                    .SetBasePath(env.ContentRootPath)
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .AddJsonFile("./Shared/appsettings.Shared.json", optional: false, reloadOnChange: true);
            }

            this.configuration = cfgBuilder
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true, reloadOnChange: true)
                .Build();

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(this.configuration)
                .CreateLogger();

            this.InitContainer(); // not used anymore we use mapped shared config

            this.AddCache(services);

            var globalControllers = Assembly.GetAssembly(typeof(ContainerController));
            services
                .AddControllers()
                .AddApplicationPart(globalControllers)
                .AddControllersAsServices();

            services.AddAutoMapper(profileAssemblyMarkerTypes);

            services.AddAutoMapperProfile(Assembly.GetExecutingAssembly());

            if (ContainerContext.Current.Configuration.UseBus)
            {
                this.AddMessaging(services,
                    consumers,
                    stateMachines,
                    definitions);
            }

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

            services.AddAuthorization();

            services
                .AddCors()
                .AddHttpContextAccessor()
                .AddControllers(options =>
                {
                    options.Filters.Add(new AuthorizeFilter());
                })
                .AddNewtonsoftJson(options =>
                {
                    //options.SerializerSettings = JsonHelper.Default;
                    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
                    options.SerializerSettings.Formatting = Formatting.Indented;
                    options.SerializerSettings.ContractResolver = new OurContractResolver(); //CamelCasePropertyNamesContractResolver();
                });

            JsonConvert.DefaultSettings = JsonHelper.GetDefault;

            if (this.env.IsDevelopment() || this.env.IsEnvironment("Test") || this.env.IsEnvironment("PreTest") || this.env.IsEnvironment("Production")) // TODO remove swagger for Prodction
            {
                services.AddSwaggerSetup(this.configuration);
            }
        }

        public void AddMessaging(IServiceCollection services, IEnumerable<Type> consumers, IEnumerable<Type> stateMachines,
            IEnumerable<(Type consumer, Type definition)> definitions = null)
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

                    if (definitions != null)
                    {
                        definitions.ForEach(d => mt.AddConsumer(d.consumer, d.definition));
                    }

                    mt.AddBus(context => this.ConfigureBus(services, context, consumers));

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

            services.AddScoped<ICache, Cache>();
        }

        private IBusControl ConfigureBus(IServiceCollection services,
            IBusRegistrationContext context,
            IEnumerable<Type> consumers)
        {
            // init messagedata repo
            IMessageDataRepository messageDataRepository = null;

            if (ContainerContext.Current.Configuration.Global.Bus.MessageData.Type == EMessageDataType.InMemory)
            {
                messageDataRepository = new RedisMessageDataRepository(ContainerContext.Current.Configuration.Global.Cache.Connection.Url);
            }
            else if (ContainerContext.Current.Configuration.Global.Bus.MessageData.Type == EMessageDataType.AzureBlob)
            {
                messageDataRepository = new AzureStorageMessageDataRepository(ContainerContext.Current.Configuration.Global.Bus.MessageData.ConString, ContainerContext.Current.Configuration.Global.Bus.MessageData.ContainerName);
            }

            IBusControl bus = null;
            if (ContainerContext.Current.Configuration.Global.Bus.BrokerType == EBrokerType.Rabbit)
            {
                bus = Bus.Factory.CreateUsingRabbitMq(rmq =>
                {
                    rmq.Message<CreateTransaction>(x =>
                    {
                        x.SetEntityName("internal.post.transaction");
                    });

                    if (messageDataRepository != null)
                    {
                        rmq.UseMessageData(messageDataRepository);
                    }

                    rmq.Host(ContainerContext.Current.Configuration.Global.Bus.Connection.Url, host =>
                    {
                        host.Username(ContainerContext.Current.Configuration.Global.Bus.Connection.Username);
                        host.Password(ContainerContext.Current.Configuration.Global.Bus.Connection.Password);
                    });

                    // rmq.UsePublishFilter(typeof(PublishAuthHeaderFilter<>), context); // we dont need
                    // rmq.UseConsumeFilter(typeof(ConsumerAuthHeaderFilter<>), context); // we dont need
                    rmq.UseHealthCheck(context);

                    if (consumers != null)
                    {
                        consumers.ForEach(consumer => rmq.ReceiveEndpoint(consumer.FullName, endpoint =>
                        {
                            // endpoint.UseRawJsonSerializer(); // not working please remove this line

                            endpoint.RethrowFaultedMessages();

                            endpoint.ConfigureConsumer(context, consumer);
                        }));
                    }

                    rmq.UseDelayedMessageScheduler();
                    rmq.Lazy = true;
                    rmq.UseInMemoryOutbox();
                    rmq.ConfigureEndpoints(context);
                });
            }
            else if (ContainerContext.Current.Configuration.Global.Bus.BrokerType == EBrokerType.AzureServiceBus)
            {
                bus = Bus.Factory.CreateUsingAzureServiceBus(asb =>
                {
                    asb.Message<CreateTransaction>(x =>
                    {
                        x.SetEntityName("createtransaction");
                    });

                    if (messageDataRepository != null)
                    {
                        asb.UseMessageData(messageDataRepository);
                    }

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
                        TokenProvider = TokenProvider.CreateAzureActiveDirectoryTokenProvider(authCallback, $"https://login.windows.net/{ContainerContext.Current.Configuration.Global.Bus.Connection.TenantId}"),
                    };

                    asb.Host(settings);

                    // cfg.UsePublishFilter(typeof(PublishAuthHeaderFilter<>), context);
                    // cfg.UseConsumeFilter(typeof(ConsumerAuthHeaderFilter<>), context);
                    asb.UseHealthCheck(context);

                    if (consumers != null)
                    {
                        consumers.ForEach(consumer => asb.ReceiveEndpoint(consumer.FullName, endpoint =>
                        {
                            // endpoint.UseRawJsonSerializer(); // not working please remove this line

                            endpoint.RethrowFaultedMessages();

                            endpoint.ConfigureConsumer(context, consumer);
                        }));
                    }

                    asb.UseServiceBusMessageScheduler();

                    asb.UseInMemoryOutbox();
                    asb.ConfigureEndpoints(context);
                });
            }

            if (bus == null)
            {
                throw new InvalidOperationException("Invalid broker type in configuration.");
            }

            Log.Logger.Information($"Bus started for: {ContainerContext.Current.Configuration.AppKey}");

            return bus;
        }

        protected void ConfigureBase(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.Configure(app, env);
        }

        private void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseExceptionMiddleware();


            app.UseRouting();

            app.UseAuthorization();
            app.UseAuthentication();

            if (env.IsDevelopment() || env.IsEnvironment("Test") || env.IsEnvironment("PreTest") || this.env.IsEnvironment("Production")) // TODO remove swagger for Prodction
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
            if (ContainerContext.Current == null || !ContainerContext.Current.Configuration.Initialized)
            {
                var section = this.configuration.GetSection(EasyConfiguration.Key);

                var config = section.Get<EasyConfiguration>();

                ContainerContext.Current = new ContainerContext(config);

                var cfg = JsonConvert.SerializeObject(ContainerContext.Current);

                Log.Logger.Information($"Inited container: {config.AppKey} -> {cfg}");
                ContainerContext.Current.Logger = Log.Logger;

                config.Initialized = true;
            }
        }
    }

    public class OurContractResolver : CamelCasePropertyNamesContractResolver
    {
        public OurContractResolver() : base()
        {
            NamingStrategy = new OurNamingStrategy();
        }
    }

    public class OurNamingStrategy : CamelCaseNamingStrategy
    {
        protected override string ResolvePropertyName(string propertyName)
        {
            //if (propertyName.Equals("ID"))
            //    return "id";

            // return the camelCase
            propertyName = base.ResolvePropertyName(propertyName);

            //if (propertyName.EndsWith("ID"))
            //    propertyName = propertyName.Substring(0, propertyName.Length - 1) + "d";

            return propertyName;
        }
    }
}
