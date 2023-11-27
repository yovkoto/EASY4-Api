namespace ConsoleTester
{
    using System.Collections.Generic;
    using System.Reflection;
    using System.Threading.Tasks;
    using AutoMapper;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Configuration.EasyConfiguration;
    using static Light.Easy.Domain.Common.Constants;

    public abstract class TesterBase
    {
        public readonly string path;
        protected IMapper mapper;
        protected EasyPrincipal user;

        public TesterBase(string key, IMapper mapper)
        {
            this.path = System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);

            this.mapper = mapper;

            var config = ContainerContext.Current.Configuration;
            config.AppKey = key;

            config.Properties = new Dictionary<string, string>()
                {
                    { ConfigurationProperties.DefaultFirstname, "Jon" },
                    { ConfigurationProperties.DefaultSurname, "Bovi" },
                    { ConfigurationProperties.DefaultTariff, "55" },
                };
            config.Global.Containers = new List<Light.Easy.Domain.Common.Configuration.EasyContainer>
                    {
                        new Light.Easy.Domain.Common.Configuration.EasyContainer() { Key = "epm", Url = "http://localhost:5001" }
                    };
            config.Local = new ContainerConfiguration()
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
                Interfaces = new List<Light.Easy.Domain.Common.Configuration.EasyConnection>()
                {
                        key == BrandKeys.Otelo ?
                        new Light.Easy.Domain.Common.Configuration.EasyConnection()
                        {
                            Id = InterfaceKeys.ApiBrand,
                            Url = "https://proxy.tradelight.net:8000/oteloproxy/test/api/brands/otelo/",
                            Username = "otelo-easy",
                            Password = "7AuYJnFqsM3JHRjW",
                            ClientId = "otelo-easy",
                            ClientSecret = "sxUtTU6NvUbTFzSS"
                        }
                        :
                        new Light.Easy.Domain.Common.Configuration.EasyConnection()
                        {
                            Id = InterfaceKeys.ApiBrand,
                            Url = "https://proxy.tradelight.net:8000/cableproxy/test",
                            Username = "PM019501",
                            Password = "e7e2b4ce429709e58036f3702ac63264906b69ec"
                        }
                }
            };

            var res = NetHelper.Run(new NetRequest()
            {
                Url = NetPath.Combine("http://localhost:5005", "configuration/containers/test"),
                Headers = new Dictionary<string, string>()
                {
                    { Security.Authorization, JwtBearerDefaults.AuthenticationScheme + " " + EasyPrincipal.GetToken(EasyPrincipal.GetSystem()) }
                }
            });

            if (res.StatusCode == System.Net.HttpStatusCode.OK)
            {
                ContainerContext.Current.Configuration.Global = JsonConvert.DeserializeObject<ContainerConfiguration>(res.Raw);
            }

            // MappingProfile m = new MappingProfile(Assembly.GetExecutingAssembly());
            // var mapperConfig = new MapperConfigurationExpression() { };
            // mapperConfig.AddProfile(typeof(AutoMapperProfile));
            // mapperConfig.AddProfile(typeof(Light.Easy.Web.Otelo.BusinessLogic.AutoMapperProfile));
            // MappingProfile.MapperInstance = new Mapper(new MapperConfiguration(mapperConfig));
            var c = new Light.Easy.Web.Otelo.Domain.Model.Customer.Customer()
            {
                Firstname = "stevo"
            };

            var cc = new CustomerDTO();

            mapper.Map(c, cc);

            // BookingRepository br = new BookingRepository(bookingContext);
            // OrderRepository or = new OrderRepository(bookingContext);

            // this.bookingService = new BookingService(br, or, MappingProfile.MapperInstance);

            // services.Configure<BlobStorageSettings>(this.configuration.GetSection(nameof(BlobStorageSettings)));
            // services.AddTransient<IStorageService, StorageService>();

            // this.storage = (IStorageService) Program.host.Services.GetRequiredService(typeof(IStorageService));
            // .BuildServiceProvider().GetService<IStorageService>();
            // this.storage = (IStorageService) services[services.Count - 1];
            this.user = EasyPrincipal.ForDemo();
        }

        public abstract Task Run();
    }
}
