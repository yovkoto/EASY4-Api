namespace Light.Easy.Domain.Web
{
    using System;
    using System.Collections.Generic;
    using System.IdentityModel.Tokens.Jwt;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Security;
    using System.Reflection;
    using System.Security.Cryptography.X509Certificates;
    using System.Threading.Tasks;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Connectivity.Domain.ContractManager;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models.Auth;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Domain.Web.Filters;
    using Light.Easy.Domain.Web.Middleware;
    using Light.Easy.Domain.Web.Middlewares;
    using Light.Easy.Domain.Web.Mvc.Controllers;
    using Light.Easy.Domain.Web.Utils;
    using Light.Easy.Domain.Web.Utils.NameFormatters;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using MassTransit.Azure.ServiceBus.Core.Configurators;
    using MassTransit.Azure.Storage.MessageData;
    using MassTransit.Definition;
    using MassTransit.MessageData;
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.HttpOverrides;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Authorization;
    using Microsoft.AspNetCore.Server.Kestrel.Core;
    using Microsoft.Azure.ServiceBus.Primitives;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Identity.Client;
    using Microsoft.IdentityModel.Tokens;
    using MongoDB.Bson.Serialization;
    using MongoDB.Bson.Serialization.Serializers;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using Sentry;
    using Serilog;
    using StackExchange.Redis.Extensions.Core.Configuration;
    using StackExchange.Redis.Extensions.Newtonsoft;

    public class EasyStartupBase
    {
        private const string CorsAllowAllOriginsPolicyName = "AllowAllOrigins";

        protected IConfiguration configuration;
        private readonly IWebHostEnvironment env;

        public static IServiceCollection Services { get; private set; }

        public EasyStartupBase(
            IConfiguration configuration,
            IWebHostEnvironment env)
        {
            this.configuration = configuration;
            this.env = env;
        }

        protected static bool ServerCertificateCustomValidation(HttpRequestMessage requestMessage, X509Certificate2 certificate, X509Chain chain, SslPolicyErrors sslErrors)
        {
            // todo: (sm 2024-02-03) make it move configurable
            if (requestMessage.RequestUri.Host.StartsWith("83.169."))
            {
                return true;
            }

            return sslErrors == SslPolicyErrors.None;
        }

        protected void ConfigureServicesBase(IServiceCollection services, params Type[] profileAssemblyMarkerTypes)
        {
            // 2024-01-15 sm: needed for the auto hubs in static methods.
            EasyStartupBase.Services = services;

            // inject the configuration directly
            services.AddSingleton(this.configuration);

            ServicePointManager.ServerCertificateValidationCallback =
                    (sender, certificate, chain, sslPolicyErrors) =>
                    {
                        if (sslPolicyErrors == System.Net.Security.SslPolicyErrors.None)
                        {
                            return true;
                        }
                        else if (sslPolicyErrors.HasFlag(System.Net.Security.SslPolicyErrors.RemoteCertificateNameMismatch))
                        {
                            if (sender is HttpWebRequest req)
                            {
                                if (req.RequestUri.DnsSafeHost.StartsWith("83.169.48.")
                                || req.RequestUri.DnsSafeHost.Contains("tradelight.net")
                                || req.RequestUri.DnsSafeHost.Contains("vf-easy.de"))
                                {
                                    return true;
                                }
                            }
                        }

                        return false;
                    };

            this.InitContainer(this.env);

            this.ConfigureBson();

            var ipSafeListConfig = this.configuration.GetSection("Easy:Auth:IpSafeList").Get<IpSafeList>();

            if (ipSafeListConfig != null)
            {
                services.AddSingleton(this.configuration.GetSection("Easy:Auth:IpSafeList").Get<IpSafeList>());
                services.AddScoped<ClientIpCheckActionFilter>();
                services.AddScoped<ModelValidationFilter>();
                services.AddScoped<OperationContextFilter>();
            }

            this.AddCache(services);

            this.AddSupport(services);

            services.AddAutoMapper(profileAssemblyMarkerTypes);

            services.AddAutoMapperProfile(Assembly.GetExecutingAssembly());

            if (ContainerContext.Current.Configuration.UseBus)
            {
                this.AddMessaging(services);
            }

            services.AddAuthentication(opt =>
            {
                opt.DefaultScheme = "SSO_OR_HARDCODED";
                opt.DefaultChallengeScheme = "SSO_OR_HARDCODED";
            })
           .AddJwtBearer("SSO", options =>
            {
                string authority = this.configuration.GetValue<string>("Easy:Auth:OpenIdConnect:DiscoveryDocument");

                // string clientId = this.configuration.GetValue<string>("Easy:Auth:OpenIdConnect:ClientId");
                string[] audiences = this.configuration.GetSection("Easy:Auth:OpenIdConnect:Audiences").Get<string[]>();

                options.Authority = authority;

                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateAudience = true,
                    ValidAudiences = audiences,

                    ValidateIssuer = true,
                    ValidIssuer = authority,

                    ValidateIssuerSigningKey = true,

                    RequireExpirationTime = true,
                    ValidateLifetime = true,
                    RequireSignedTokens = true
                };

                options.RequireHttpsMetadata = false;

                options.Events = new JwtBearerEvents()
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];

                        if (!string.IsNullOrEmpty(accessToken))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    }
                };
            })
           .AddJwtBearer("HARDCODED", x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = false;

                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(Common.Constants.Security.JwtKey)),

                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = false // else token has no expiration error
                };

                x.Events = new JwtBearerEvents()
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];

                        if (!string.IsNullOrEmpty(accessToken))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    }
                };
            })
           .AddPolicyScheme("SSO_OR_HARDCODED", "SSO_OR_HARDCODED", options =>
           {
               options.ForwardDefaultSelector =
               context =>
               {
                   string authorization = context.Request.Headers["Authorization"];

                   if (!string.IsNullOrEmpty(authorization) && authorization.StartsWith("Bearer "))
                   {
                       var token = authorization.Substring("Bearer ".Length).Trim();
                       var jwtHandler = new JwtSecurityTokenHandler();
                       var jwtTokenRaw = jwtHandler.ReadJwtToken(token);

                       if (jwtHandler.CanReadToken(token) && !string.IsNullOrEmpty(jwtTokenRaw.Issuer))
                       {
                           if (jwtTokenRaw.Issuer == this.configuration.GetValue<string>("Easy:Auth:OpenIdConnect:DiscoveryDocument"))
                           {
                               return "SSO";
                           }
                       }
                   }

                   return "HARDCODED";
               };
           });

            services
                .AddAuthorization(options =>
                {
                    options.DefaultPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
                        .RequireAuthenticatedUser()
                        .AddAuthenticationSchemes("SSO_OR_HARDCODED")
                        .Build();

                    options.AddPolicy(Policies.SmsSender, policy => policy.Requirements.Add(new AuthPolicies.SmsSenderRequirement(this.configuration.GetSection("Easy:Auth:SmsSenderAllowedClients").Get<string[]>(), new string[] { Roles.Bridge.SmsSender })));
                    options.AddPolicy(Policies.Authenticated, policy => policy.RequireRole(Roles.PortalAdministrator, Roles.E3User));
                    options.AddPolicy(Policies.ActivateDeactivate, policy => policy.RequireRole(Roles.PortalAdministrator, Roles.Positions.Bo, Roles.Positions.Hl, Roles.ShopManager, Roles.UserManager, Roles.Positions.Vb, Roles.Positions.Vl));

                    options.AddPolicy(Policies.AlowedClientApps, policy => policy.RequireAssertion(x =>
                    {
                        var allowedClients = new HashSet<string>(this.configuration.GetSection("Easy:Auth:OpenIdConnect:Audiences").Get<IEnumerable<string>>().Distinct());
                        var audClaim = x.User.Claims.FirstOrDefault(x => x.Type == "aud");
                        if (audClaim != null && !string.IsNullOrEmpty(audClaim.Value))
                        {
                            return allowedClients.Contains(audClaim.Value);
                        }

                        return false;
                    }));

                    // options.DefaultPolicy = options.GetPolicy(Policies.Authenticated);
                    // options.FallbackPolicy = options.GetPolicy(Policies.Authenticated); // kp commented as it restricts all endpoints like /swagger/*.js and etc.
                });

            // services.AddAuthorization(options => options.AddPolicy("AllowedIpsPolicy", policy => policy.Requirements.Add(new ClientIpRequirement()))); // TODO IP AUTH
            if (this.env.IsDevelopment())
            {
                services.AddCors(options =>
                {
                    options.AddPolicy(
                        CorsAllowAllOriginsPolicyName,
                        builder =>
                        {
                            builder
                                .AllowAnyHeader()
                                .AllowAnyMethod()
                                .SetIsOriginAllowed(host => true)
                                .AllowCredentials();
                        });
                });
            }

            var globalControllers = Assembly.GetAssembly(typeof(ContainerController));
            services

            // .AddCors(options => options.AddPolicy(
            //     name: this.MyAllowSpecificOrigins,
            //     builder =>
            //                   {
            //                       builder.AllowAnyMethod()
            //                       .AllowAnyHeader()
            //                       .SetIsOriginAllowed((origin) => true);
            //                   }))
            .AddHttpContextAccessor()
            .AddControllers(options =>
            {
                options.Filters.Add(new AuthorizeFilter());
                options.Filters.Add(new ModelValidationFilter());
                options.Filters.Add(new OperationContextFilter());
            })
            .AddApplicationPart(globalControllers)
            .AddControllersAsServices()
            .AddNewtonsoftJson(options =>
            {
                // options.SerializerSettings = JsonHelper.Default;
                options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;

                // 2022-02-15 sm reduce size of json
                options.SerializerSettings.DefaultValueHandling = DefaultValueHandling.Ignore;
                options.SerializerSettings.Formatting = Formatting.Indented;
                options.SerializerSettings.ContractResolver = new OurContractResolver(); // CamelCasePropertyNamesContractResolver();
                options.SerializerSettings.Converters.Add(new StringEnumConverter());
                options.SerializerSettings.Converters.Add(new JsonConverters.JsonClaimConverter());
                options.SerializerSettings.Converters.Add(new JsonConverters.JsonClaimsPrincipalConverter());
                options.SerializerSettings.Converters.Add(new JsonConverters.JsonClaimsIdentityConverter());
            });

            services.Configure<ApiBehaviorOptions>(opt =>
            {
                opt.SuppressModelStateInvalidFilter = true;
            });

            services.Configure<KestrelServerOptions>(options =>
            {
                options.Limits.MaxRequestBodySize = long.MaxValue;
            });

            JsonConvert.DefaultSettings = JsonHelper.GetDefault;
            BsonSerializer.RegisterSerializer(new ObjectSerializer(type => ObjectSerializer.AllAllowedTypes(type)));

            if (this.env.IsDevelopment() || this.env.IsEnvironment("Test"))
            {
                services.AddSwaggerSetup(this.configuration);
            }

            services.AddHealthChecks().AddCheck<Utils.HealthChecks.RedisHealthCheck>("redis_health_check");

            var serviceProvider = services.BuildServiceProvider();
            var mongoService = serviceProvider.GetRequiredService<IMongoService>();
            mongoService.CreateIndexesAuto().GetAwaiter().GetResult();
        }

        public void AddMessaging(IServiceCollection services)
        {
            services
                .AddMassTransit(mt =>
                {
                    Log.Logger.Information($"Configure bus for: {ContainerContext.Current.Configuration.AppKey}");

                    if (ContainerContext.Current.Configuration.Global.Bus.Repository == null || ContainerContext.Current.Configuration.Global.Bus.Repository.Type == EBusRepositoryType.Redis)
                    {
                        mt.SetRedisSagaRepositoryProvider(configurator =>
                        {
                            configurator.ConcurrencyMode = MassTransit.RedisIntegration.ConcurrencyMode.Pessimistic;
                            configurator.Expiry = new TimeSpan(24, 0, 0);
                            configurator.DatabaseConfiguration(ContainerContext.Current.Configuration.Global.Cache.Connection.Url);
                        });
                    }
                    else if (ContainerContext.Current.Configuration.Global.Bus.Repository.Type == EBusRepositoryType.Mongo)
                    {
                        mt.SetMongoDbSagaRepositoryProvider(r =>
                        {
                            r.Connection = ContainerContext.Current.Configuration.Global.Bus.Repository.Url;
                            r.CollectionNameFormatter(opt =>
                            {
                                return new LightMongoCollectionNameFormatter();
                            });
                        });
                    }

                    IMessageDataRepository messageDataRepository = null;

                    if (ContainerContext.Current.Configuration.Global.Bus.MessageData.Type == EMessageDataType.InMemory)
                    {
                        messageDataRepository = new RedisMessageDataRepository(ContainerContext.Current.Configuration.Global.Cache.Connection.Url, null);
                    }
                    else if (ContainerContext.Current.Configuration.Global.Bus.MessageData.Type == EMessageDataType.AzureBlob)
                    {
                        messageDataRepository = new AzureStorageMessageDataRepository(ContainerContext.Current.Configuration.Global.Bus.MessageData.ConString, ContainerContext.Current.Configuration.Global.Bus.MessageData.ContainerName);
                    }

                    services.AddSingleton(messageDataRepository);

                    mt.SetEndpointNameFormatter(new LightCaseEndpointNameFormatter(true));

                    var entryAssembly = Assembly.GetEntryAssembly();

                    mt.AddConsumers(entryAssembly);
                    mt.AddSagaStateMachines(entryAssembly);
                    mt.AddSagas(entryAssembly);
                    mt.AddActivities(entryAssembly);

                    mt.AddBus(context => this.ConfigureBus(services, context));
                });

            services.AddMassTransitHostedService(true);
        }

        public void AddCache(IServiceCollection services)
        {
            Log.Logger.Information($"Configure cache for: {ContainerContext.Current.Configuration.AppKey} ({Environment.MachineName})");

            services.AddStackExchangeRedisExtensions<NewtonsoftSerializer>((options) =>
            {
                return new RedisConfiguration
                {
                    ConnectionString = ContainerContext.Current.Configuration.Global.Cache.Connection.Url,
                    AbortOnConnectFail = false,
                    SyncTimeout = 7_000,
                };
            });

            services.AddSingleton<ICache, Cache>();
        }

        private void AddSupport(IServiceCollection services)
        {
            var a = ContainerContext.Current.Configuration;
            if (ContainerContext.Current.Configuration.Global.Bus.Repository.Type == EBusRepositoryType.Mongo)
            {
                services
                    .AddSingleton<IMongoService, MongoService>(provider => new MongoService(ContainerContext.Current.Configuration.Global.Bus.Repository.Url));
            }
        }

        private IBusControl ConfigureBus(IServiceCollection services, IBusRegistrationContext context)
        {
            IBusControl bus = null;

            if (ContainerContext.Current.Configuration.Global.Bus.BrokerType == EBrokerType.Rabbit)
            {
                bus = Bus.Factory.CreateUsingRabbitMq(rmq =>
                {
                    rmq.Message<CreateTransaction>(x =>
                    {
                        x.SetEntityName("createtransaction");
                    });

                    rmq.UseMessageData(context.GetRequiredService<IMessageDataRepository>());

                    rmq.Host(ContainerContext.Current.Configuration.Global.Bus.Connection.Url, host =>
                    {
                        host.Username(ContainerContext.Current.Configuration.Global.Bus.Connection.Username);
                        host.Password(ContainerContext.Current.Configuration.Global.Bus.Connection.Password);
                    });

                    rmq.UseHealthCheck(context);

                    rmq.UseDelayedMessageScheduler();

                    rmq.Lazy = true;

                    // 2024-01-31 sm: disabled due INlobUploadRequest timeouts.
                    // rmq.UseMessageScope(services.BuildServiceProvider());

                    rmq.UseInMemoryOutbox();

                    rmq.ConfigureEndpoints(context);

                    /* 2024-01-19 sm: disabled due errors IServiceProvider disposed (https://github.com/MassTransit/MassTransit/issues/1978)
                    rmq.UseConsumeFilter(typeof(ConsumeAuthHeaderFilter<>), context);
                    rmq.UseSendFilter(typeof(SendAuthHeaderFilter<>), context);
                    */

                    rmq.ConnectConsumeObserver(new ConsumeObserver());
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

                    asb.UseMessageData(context.GetRequiredService<IMessageDataRepository>());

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

                    asb.UseServiceBusMessageScheduler();

                    // 2024-01-31 sm: disabled due INlobUploadRequest timeouts.
                    // asb.UseMessageScope(services.BuildServiceProvider());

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

            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
            });

            app.UseExceptionMiddleware();

            app.UseRouting();

            // if (!env.IsDevelopment())
            // {
            //     //app.UseSentryTracing();
            //     //SentrySdk.CaptureMessage("Hello Sentry");
            // }
            if (env.IsDevelopment())
            {
                app.UseCors(CorsAllowAllOriginsPolicyName);
            }

            app.UseAuthentication(); // 1 order is important
            app.UseAuthorization();  // 2 order is important

            app.UseMiddleware<Middlewares.EnrichSerilogMiddleware>();

            if (env.IsDevelopment() || env.IsEnvironment("Test"))
            {
                app.SetupSwaggerUi(this.configuration, this.env);
            }

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "Main",
                    pattern: "main/auth/info",
                    defaults: new { controller = "Main", action = "AuthorizationInfo" });
                endpoints.MapControllers();
                endpoints.MapHealthChecks("/health").WithMetadata(new AllowAnonymousAttribute());
            });
        }

        /// <summary>
        /// Will get some basic settings from the gateway/router.
        /// </summary>
        private void InitContainer(IWebHostEnvironment env)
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

                ContainerContext.Current.Configuration.Mode = EMode.dev;

                if (env.IsProduction())
                {
                    ContainerContext.Current.Configuration.Mode = EMode.prod;
                }
                else if (env.IsStaging())
                {
                    ContainerContext.Current.Configuration.Mode = EMode.staging;
                }
                else if (env.IsEnvironment("Test"))
                {
                    ContainerContext.Current.Configuration.Mode = EMode.staging;
                }
            }
        }

        private void ConfigureBson()
        {
            if (!BsonClassMap.IsClassMapRegistered(typeof(EasyPrincipal)))
            {
                BsonClassMap.RegisterClassMap<EasyPrincipal>(cm =>
                {
                    cm.AutoMap();
                    cm.SetDiscriminator("EasyPrincipal");
                });
            }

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
