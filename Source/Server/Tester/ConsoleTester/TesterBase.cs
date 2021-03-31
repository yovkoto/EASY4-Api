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
    using Light.Easy.Web.Log.DataAccess;
    using Microsoft.Extensions.Configuration;
    using AutoMapper;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Models.DTO.Booking;
    using AutoMapper.Configuration;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Security;
    using Microsoft.Extensions.Caching.StackExchangeRedis;
    using Light.Easy.Cache.Redis;
    using StackExchange.Redis;

    public abstract class TesterBase
    {
        public readonly string path;

        protected BookingService bookingService;
        protected IMapper mapper;
        protected Light.Easy.Domain.Abstractions.ICache cache;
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
                    { Constants.ConfigurationProperties.DefaultFirstname, "Jon" },
                    { Constants.ConfigurationProperties.DefaultSurname, "Bovi" },
                    { Constants.ConfigurationProperties.DefaultTariff, "55" },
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

            var res = NetHelper.Run(new NetRequest() { Url = NetPath.Combine("http://localhost:5005", "configuration/containers") });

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


            BookingDbContext ctx = new BookingDbContext(configuration);
            BookingRepository br = new BookingRepository(ctx);
            OrderRepository or = new OrderRepository(ctx);

            this.bookingService = new BookingService(br, or, MappingProfile.MapperInstance);


            this.cache = new ConsoleCache(new RedisCache(new RedisCacheOptions()
            {
                ConfigurationOptions = new ConfigurationOptions()
                {
                    AbortOnConnectFail = false,
                    SyncTimeout = 3000,
                    EndPoints = { { ContainerContext.Current.Configuration.Global.Cache.Connection.Url } }
                }
            }));

            this.user = EasyPrincipal.ForDemo();
        }

        public abstract Task Run();
    }
}
