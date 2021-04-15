namespace ConsoleTester
{
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Utils;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using static Light.Easy.Domain.Shared.Configuration.EasyConfiguration;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;
    using System.Reflection;
    using Light.Easy.Domain.Common;
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Booking.DataAccess;
    using Microsoft.Extensions.Configuration;
    using AutoMapper;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Models.DTO.Booking;
    using AutoMapper.Configuration;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Cache.Redis;
    using StackExchange.Redis.Extensions.Core.Abstractions;
    using StackExchange.Redis.Extensions.Newtonsoft;
    using Microsoft.Extensions.DependencyInjection;
    using StackExchange.Redis.Extensions.Core.Configuration;
    using Light.Easy.Core.Storage.Azure.BusinessLogic;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Microsoft.WindowsAzure.Storage.Shared.Protocol;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Serilog;
    using Microsoft.EntityFrameworkCore;

    public abstract class TesterBase
    {
        public readonly string path;

        protected BookingService bookingService;
        protected IMapper mapper;
        protected ICache cache;
        protected IStorageService storage;
        protected EasyPrincipal user;
        protected Microsoft.Extensions.Configuration.IConfiguration configuration;

        public TesterBase(string key)
        {
            path = System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);

            ContainerContext.Current = new ContainerContext(new Light.Easy.Domain.Shared.Configuration.EasyConfiguration()
            {
                AppKey = key,
                Properties = new Dictionary<string, string>()
                {
                    { Light.Easy.Domain.Common.Constants.ConfigurationProperties.DefaultFirstname, "Jon" },
                    { Light.Easy.Domain.Common.Constants.ConfigurationProperties.DefaultSurname, "Bovi" },
                    { Light.Easy.Domain.Common.Constants.ConfigurationProperties.DefaultTariff, "55" },
                },
                Global = new Light.Easy.Domain.Shared.Configuration.EasyConfiguration.ContainerConfiguration()
                {
                    Cache = new Light.Easy.Domain.Shared.Configuration.EasyCacheConfiguration()
                    {
                        Connection = new Light.Easy.Domain.Shared.Configuration.EasyConnection()
                        {
                            Url = "localhost:6379"
                        }
                    },
                    Containers = new List<Light.Easy.Domain.Shared.Configuration.EasyContainer>
                    {
                        new Light.Easy.Domain.Shared.Configuration.EasyContainer() { Key = "epm", Url = "http://localhost:5001" }
                    }
                },
                Local = new ContainerConfiguration()
                {
                    /*
                        MAGMA API User Credential - INT
                        API-User: otelo-easy
                        Password: 7AuYJnFqsM3JHRjW
                        Client_ID: otelo-easy
                        Client_Secret: sxUtTU6NvUbTFzSS

                        MAGMA API User Credential - STAGE
                        API-User: otelo-easy
                        Password: oy9TKQn4RgJjGDwp

                        Client_ID: otelo-easy
                        Client_Secret: NhZaLmeS45SzzKMc

                        Now:
                            username = "otelo-easy",
                            password = "7AuYJnFqsM3JHRjW",
                            clientId = "otelo",
                            clientSecret = "87BZfmQ4YBvNKBvN"

                    */
                    Interfaces = new List<Light.Easy.Domain.Shared.Configuration.EasyConnection>() {
                        key == BrandKeys.Otelo ?
                        new Light.Easy.Domain.Shared.Configuration.EasyConnection() {
                            Id = InterfaceKeys.ApiBrand,
                            Url = "https://devproxy-int-otelo.tradelight.net/api/brands/otelo/",
                            Username = "otelo-easy",
                            Password = "7AuYJnFqsM3JHRjW",
                            ClientId = "otelo-easy",
                            ClientSecret = "sxUtTU6NvUbTFzSS"
                        }
                        :
                        new Light.Easy.Domain.Shared.Configuration.EasyConnection() {
                            Id = InterfaceKeys.ApiBrand,
                            Url = "https://devproxy-int-kabel.tradelight.net",
                            Username = "PM019501",
                            Password = "e7e2b4ce429709e58036f3702ac63264906b69ec"
                        }
                    }
                }
            });

            var res = NetHelper.Run(new NetRequest() { 
                Url = NetPath.Combine("http://localhost:5005", "configuration/containers/test"),
                Headers = new Dictionary<string, string>() {
                    { Light.Easy.Domain.Common.Constants.Security.Authorization, "Bearer " + EasyPrincipal.GetToken(EasyPrincipal.GetSystem()) }
                }
            });

            if (res.StatusCode == System.Net.HttpStatusCode.OK)
            {
                ContainerContext.Current.Configuration.Global = JsonConvert.DeserializeObject<ContainerConfiguration>(res.Raw);
            }

            this.configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();

            MappingProfile m = new MappingProfile(Assembly.GetExecutingAssembly());

            var config = new MapperConfigurationExpression() { };
            config.AddProfile(typeof(Light.Easy.Booking.BusinessLogic.AutoMapperProfile));
            config.AddProfile(typeof(Light.Easy.Web.Otelo.BusinessLogic.AutoMapperProfile));
            MappingProfile.MapperInstance = new Mapper(new MapperConfiguration(config));

            var c = new Light.Easy.Web.Otelo.Domain.Model.Customer.Customer()
            {
                firstname = "stevo"
            };

            var cc = new CustomerDTO();

            MappingProfile.MapperInstance.Map(c, cc);


            //DbContext ctx = new DbContext(configuration);
            var optionsBuilder = new DbContextOptionsBuilder<DbContext>();
            optionsBuilder.UseSqlServer(this.configuration.GetConnectionString("easyDatabase"));
            //optionsBuilder.Options

            BookingDbContext ctx = new BookingDbContext(this.configuration);
            BookingRepository br = new BookingRepository(ctx);
            OrderRepository or = new OrderRepository(ctx);

            this.bookingService = new BookingService(br, or, MappingProfile.MapperInstance);

            var services = new Microsoft.Extensions.DependencyInjection.ServiceCollection();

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

            this.cache = new Cache(services.BuildServiceProvider().GetService<IRedisDatabase>(), true);

            //services.Configure<BlobStorageSettings>(this.configuration.GetSection(nameof(BlobStorageSettings)));
            //services.AddTransient<IStorageService, StorageService>();

            this.storage = (IStorageService) Program.host.Services.GetRequiredService(typeof(IStorageService));
                //.BuildServiceProvider().GetService<IStorageService>();
            //this.storage = (IStorageService) services[services.Count - 1];

            this.user = EasyPrincipal.ForDemo();
        }

        public abstract Task Run();
    }
}
