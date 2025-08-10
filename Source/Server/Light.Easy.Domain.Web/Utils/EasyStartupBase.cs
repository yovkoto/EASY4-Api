namespace Light.Easy.Domain.Web
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Security;
    using System.Reflection;
    using System.Security.Cryptography.X509Certificates;
    using System.Threading.Tasks;
    using Azure.Identity;
    using Azure.Storage.Blobs;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Connectivity.Domain.ContractManager;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Infrastructure.Swagger;
    using Light.Easy.Domain.Shared.Models.Auth;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Domain.Web.Filters;
    using Light.Easy.Domain.Web.Middleware;
    using Light.Easy.Domain.Web.Mvc.Controllers;
    using Light.Easy.Domain.Web.Utils;
    using Light.Easy.Domain.Web.Utils.NameFormatters;
    using Light.Easy.Domain.Web.Utils.OpenIdConnect;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using MassTransit.AzureStorage.MessageData;
    using MassTransit.Definition;
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Http.Extensions;
    using Microsoft.AspNetCore.HttpOverrides;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Authorization;
    using Microsoft.AspNetCore.Server.Kestrel.Core;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.IdentityModel.JsonWebTokens;
    using Microsoft.IdentityModel.Tokens;
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization;
    using MongoDB.Bson.Serialization.Serializers;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using Newtonsoft.Json.Linq;
    using Serilog;
    using StackExchange.Redis.Extensions.Core.Configuration;
    using StackExchange.Redis.Extensions.Newtonsoft;
    using static Light.Easy.Domain.Common.Constants;

    public class EasyStartupBase
    {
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
                opt.DefaultScheme = Constants.AuthSchema.SSO;

                opt.DefaultChallengeScheme = Constants.AuthSchema.SSO;
            })
           .AddJwtBearer(Constants.AuthSchema.SSO, options =>
            {
                string authority = this.configuration.GetValue<string>("Easy:Auth:OpenIdConnect:DiscoveryDocument");

                // string clientId = this.configuration.GetValue<string>("Easy:Auth:OpenIdConnect:ClientId");
                string[] audiences = this.configuration.GetSection("Easy:Auth:OpenIdConnect:Audiences").Get<string[]>();

                // options.Authority = authority;
                options.UseSecurityTokenValidators = false;
                options.RequireHttpsMetadata = true;

                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateAudience = true,

                    ValidAudiences = audiences,

                    ValidateIssuer = true,

                    ValidIssuer = authority,

                    ValidateIssuerSigningKey = true,

                    RequireExpirationTime = true,

                    ValidateLifetime = true,

                    ConfigurationManager = new LightConfigurationManager(authority),

                    RequireSignedTokens = true
                };

                options.Events = new JwtBearerEvents()
                {
                    OnAuthenticationFailed = context =>
                    {
                        // Return 403 Forbidden on authentication failure
                        context.Response.StatusCode = 403;

                        context.Response.ContentType = Constants.HttpContentType.ApplicationJson;

                        return context.Response.WriteAsync(string.Empty);
                    },
                    OnTokenValidated = context =>
                    {
                        //var claimsIdentity = context.Principal.Identity as ClaimsIdentity;

                        //if (claimsIdentity != null && !claimsIdentity.HasClaim(c => c.Type == "required-claim"))
                        //{
                        //    context.Fail("Missing required claim.");
                        //}

                        return Task.CompletedTask;
                    },
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];

                        if (!string.IsNullOrEmpty(accessToken))
                        {
                            context.Token = accessToken;
                        }

                        if (this.IsBlacklisted(context.Request))
                        {
                            context.Response.StatusCode = (int)HttpStatusCode.Conflict;
                            context.Response.ContentType = Constants.HttpContentType.ApplicationJson;
                            return context.Response.WriteAsync(JsonConvert.SerializeObject(new ApiError() { Status = context.Response.StatusCode, Detail = new ApiErrorDetail() { Text = "Blacklist" } }));
                        }

                        return Task.CompletedTask;
                    },
                    OnChallenge = context =>
                    {
                        return this.HandleChallange(context);
                    }
                };
            })
           ;

            services
                .AddAuthorization(options =>
                {
                    options.DefaultPolicy = new AuthorizationPolicyBuilder()
                        //.RequireAssertion(_ => true)
                        .RequireAuthenticatedUser()
                        .AddAuthenticationSchemes(Constants.AuthSchema.SSO)
                        .Build();

                    var clients = this.configuration.GetSection("Easy:Auth:SmsSenderAllowedClients").Get<string[]>();

                    options.AddPolicy(Policies.SmsSender, policy => policy.Requirements.Add(new AuthPolicies.SmsSenderRequirement(clients, new string[] { Roles.Bridge.SmsSender })));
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
                });

            if (this.env.IsDevelopment())
            {
                services.AddCors(options =>
                {
                    options.AddPolicy(
                        Constants.Security.Cors.CorsPolicyName,
                        builder =>
                        {
                            builder
                                .AllowAnyOrigin()
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                        });
                });
            }
            else // We are on Test or Prod
            {
                services.AddCors(options =>
                {
                    options.AddPolicy(
                        Constants.Security.Cors.CorsPolicyName,
                        builder =>
                        {
                            builder
                                .WithOrigins(this.configuration.GetValue<string>(Constants.Security.Cors.CorsAlowedOrigins))
                                .AllowAnyHeader()
                                .AllowAnyMethod()
                                .AllowCredentials();
                        });
                });
            }

            services.AddScoped<LogRequestTimingFilter>();

            var globalControllers = Assembly.GetAssembly(typeof(ContainerController));
            services
            .AddHttpContextAccessor()
            .AddControllers(options =>
            {
                options.Filters.Add(new AuthorizeFilter());
                options.Filters.Add(new ModelValidationFilter());
                options.Filters.Add(new OperationContextFilter());
                options.Filters.AddService<LogRequestTimingFilter>();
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

            if (!this.env.IsProduction())
            {
                services.AddSwaggerSetup(this.configuration);
            }

            services.AddHealthChecks().AddCheck<Utils.HealthChecks.RedisHealthCheck>("redis_health_check");

            this.AddPerContainer(services);
        }

        private bool IsBlacklisted(HttpRequest request)
        {
            bool check = false;

            if (ContainerContext.Current.Configuration.Security.Blacklist != null && ContainerContext.Current.Configuration.Security.Blacklist.NeedCheck)
            {
                if (request.Headers.ContainsKey(Constants.HttpHeaders.Authorization))
                {
                    // Need this for the SCIM basic auth.
                    if (request.Headers[Constants.HttpHeaders.Authorization].ToString().StartsWith("Basic"))
                    {
                        return false;
                    }

                    var bl = Blacklist.CreteInstance();

                    string key = string.Empty;

                    if (ContainerContext.Current.Configuration.Security.Blacklist.Token)
                    {
                        var token = SecurityHelper.DecodeJwt(request.Headers[Constants.HttpHeaders.Authorization]);

                        key = token.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Jti)?.Value;

                        check = bl.CheckTokenAsync(key).Result;
                    }

                    if (!check && ContainerContext.Current.Configuration.Security.Blacklist.Token)
                    {
                        var pr = EasyPrincipal.FromToken(request.Headers[Constants.HttpHeaders.Authorization]);

                        check = bl.CheckTokenAsync(pr.Username).Result;
                    }
                }
            }

            return check;
        }

        /// <summary>
        /// Will executye some logic depending on the current container.
        /// </summary>
        /// <param name="services">Collection <see cref="IServiceCollection"/>.</param>
        private void AddPerContainer(IServiceCollection services)
        {
            try
            {
                if (ContainerContext.Current.Configuration.AppKey == Constants.Containers.Gateway)
                {
                    var serviceProvider = services.BuildServiceProvider();

                    var mongoService = serviceProvider.GetRequiredService<IMongoService>();

                    mongoService.CreateIndexesAuto().GetAwaiter().GetResult();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        private void AddMessaging(IServiceCollection services)
        {
            services.AddMassTransit(mt =>
            {
                if (ContainerContext.Current.Configuration.Global.Bus.Repository == null || ContainerContext.Current.Configuration.Global.Bus.Repository.Type == EBusRepositoryType.Redis)
                {
                    mt.SetRedisSagaRepositoryProvider(configurator =>
                    {
                        configurator.ConcurrencyMode = ConcurrencyMode.Pessimistic;
                        configurator.Expiry = new TimeSpan(24, 0, 0);
                        configurator.DatabaseConfiguration(ContainerContext.Current.Configuration.Global.Cache.Connection.Url);
                    });
                }
                else if (ContainerContext.Current.Configuration.Global.Bus.Repository.Type == EBusRepositoryType.Mongo)
                {
                    mt.SetMongoDbSagaRepositoryProvider(configurator =>
                    {
                        configurator.Connection = ContainerContext.Current.Configuration.Global.Bus.Repository.Url;
                        configurator.CollectionNameFormatter(opt =>
                        {
                            return new LightMongoCollectionNameFormatter();
                        });
                    });
                }

                IMessageDataRepository messageDataRepository = null;

                if (ContainerContext.Current.Configuration.Global.Bus.MessageData.Type == EMessageDataType.InMemory)
                {
                    messageDataRepository = new RedisMessageDataRepository(ContainerContext.Current.Configuration.Global.Cache.Connection.Url, ContainerContext.Current.Configuration.Global.Cache.CleanUp);
                }
                else if (ContainerContext.Current.Configuration.Global.Bus.MessageData.Type == EMessageDataType.AzureBlob)
                {
                    if (this.env.IsStaging())
                    {
                        BlobServiceClient client = new BlobServiceClient(new Uri($"https://{ContainerContext.Current.Configuration.Global.Bus.MessageData.ConString}.blob.core.windows.net"), new DefaultAzureCredential());
                    }

                    string containerName = ContainerContext.Current.Configuration.Global.Bus.MessageData.ContainerName;
                    messageDataRepository = new AzureStorageMessageDataRepository(ContainerContext.Current.Configuration.Global.Bus.MessageData.ConString, containerName);
                }

                services.AddSingleton(messageDataRepository);

                mt.SetEndpointNameFormatter(new LightCaseEndpointNameFormatter(true));

                var entryAssembly = Assembly.GetEntryAssembly();

                mt.AddConsumers(entryAssembly);
                mt.AddSagaStateMachines(entryAssembly);
                mt.AddSagas(entryAssembly);
                mt.AddActivities(entryAssembly);

                this.SetBrokerType(mt);
            });
        }

        private void SetBrokerType(IBusRegistrationConfigurator mt)
        {
            if (ContainerContext.Current.Configuration.Global.Bus.BrokerType == EBrokerType.Rabbit)
            {
                mt.UsingRabbitMq((context, rmq) =>
                {
                    rmq.UseNewtonsoftJsonSerializer();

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

                    // rmq.UseHealthCheck(context);
                    rmq.UseDelayedMessageScheduler();
                    rmq.Lazy = true;
                    rmq.UseInMemoryOutbox(context, null);

                    rmq.ConfigureEndpoints(context);
                });
            }
            else if (ContainerContext.Current.Configuration.Global.Bus.BrokerType == EBrokerType.AzureServiceBus)
            {
                mt.UsingAzureServiceBus((context, asb) =>
                {
                    asb.UseNewtonsoftJsonSerializer();

                    asb.Message<CreateTransaction>(x =>
                    {
                        x.SetEntityName("createtransaction");
                    });

                    asb.UseMessageData(context.GetRequiredService<IMessageDataRepository>());

                    asb.Host(new Uri(ContainerContext.Current.Configuration.Global.Bus.Connection.Url), (conf) =>
                    {
                        conf.TransportType = Azure.Messaging.ServiceBus.ServiceBusTransportType.AmqpWebSockets;

                        if (!this.env.IsStaging())
                        {
                            conf.TokenCredential = new ClientSecretCredential(ContainerContext.Current.Configuration.Global.Bus.Connection.TenantId, ContainerContext.Current.Configuration.Global.Bus.Connection.ClientId, ContainerContext.Current.Configuration.Global.Bus.Connection.ClientSecret);
                        }
                        else
                        {
                            var defAzureCredOpts = new DefaultAzureCredentialOptions();
                            conf.TokenCredential = new DefaultAzureCredential(defAzureCredOpts);
                        }
                    });

                    // asb.UseHealthCheck(context);
                    asb.UseServiceBusMessageScheduler();

                    asb.UseInMemoryOutbox(context, null);
                    asb.ConfigureEndpoints(context);
                });
            }
            else
            {
                throw new InvalidOperationException("Invalid broker type in configuration.");
            }
        }

        private void AddCache(IServiceCollection services)
        {
            if (!this.env.IsStaging())
            {
                Log.Logger.Information($"Configure cache for: {ContainerContext.Current.Configuration.AppKey} ({Environment.MachineName})");
            }
            else
            {
                Log.Logger.Information($"Configure cache for: {ContainerContext.Current.Configuration.AppKey} {ContainerContext.Current.Configuration.Global.Cache.Connection.Url} ({Environment.MachineName})");
            }

            services.AddStackExchangeRedisExtensions<NewtonsoftSerializer>((options) =>
            {
                return new List<RedisConfiguration>
                {
                    new RedisConfiguration()
                    {
                        ConnectionString = ContainerContext.Current.Configuration.Global.Cache.Connection.Url,
                        AbortOnConnectFail = false,
                        SyncTimeout = 7_000,
                    }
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

            // services.AddScoped<ISecurityHelper, SecurityHelper>();
        }

        protected void ConfigureBase(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.Configure(app, env);

            EasyServiceLocator.ServiceProvider = app.ApplicationServices;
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

            // SCIM, for example, uses it's own exception handling (VF want specific error structure)
            if (ContainerContext.Current.Configuration.Global.HasOwnExceptionHandling)
            {
                app.UseExceptionHandler(_ => { });
            }
            else
            {
                app.UseExceptionMiddleware();
            }

            if (!env.IsProduction())
            {
                app.SetupSwaggerUi(this.configuration, this.env);
            }

            app.UseRouting();

            // if (env.IsProduction())
            // {
            //     //app.UseSentryTracing();
            //     //SentrySdk.CaptureMessage("Hello Sentry");
            // }

            app.UseCors(Constants.Security.Cors.CorsPolicyName);

            app.UseAuthentication(); // 1 order is important
            app.UseAuthorization();  // 2 order is important

            app.UseMiddleware<Middlewares.EnrichSerilogMiddleware>();

            // Swagger middleware
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.RoutePrefix = "swagger"; // /support/swagger
                c.SwaggerEndpoint("v1/swagger.json", "Support API v1");
            });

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

                ContainerContext.Current = new ContainerContext(config, env);

                var cfg = JsonConvert.SerializeObject(ContainerContext.Current);

                Log.Logger.Information($"Initiate container: {config.AppKey} {env.EnvironmentName}-> {cfg}");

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
            const GuidRepresentation guidRepresentation = GuidRepresentation.Standard;

            BsonSerializer.RegisterSerializer(new GuidSerializer(guidRepresentation));


            var objectSerializer = new ObjectSerializer(
                                                            BsonSerializer.LookupDiscriminatorConvention(typeof(object)),
                                                            guidRepresentation,
                                                            type => ObjectSerializer.AllAllowedTypes(type)
                                                       );

            BsonSerializer.RegisterSerializer(objectSerializer);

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

        private Task HandleChallange(JwtBearerChallengeContext context)
        {
            // Skip the default logic.
            context.HandleResponse();

            var payload = new JObject
            {
                ["error"] = context.Error,
                ["error_description"] = context.ErrorDescription,
                ["error_uri"] = context.Request.GetDisplayUrl()
            };

            var pl = new ApiError()
            {
                Status = (int)HttpStatusCode.Unauthorized,
                Title = context.Error,
                Url = context.Request.GetDisplayUrl(),
                Detail = new ApiErrorDetail()
                {
                    Code = string.Format(ErrorCodes.Security.JwtIssue, (int)HttpStatusCode.Unauthorized),
                    Text = context.ErrorDescription
                }
            };

            if (!context.Response.HasStarted)
            {
                context.Response.ContentType = Constants.HttpContentType.ApplicationJson;

                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            }

            return context.Response.WriteAsync(JsonHelper.Serialize(pl, JsonHelper.Default));
        }
    }
}
