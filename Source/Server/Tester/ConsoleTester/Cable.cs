namespace ConsoleTester
{
    using System.Threading.Tasks;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Cable.BusinessLogic;
    using Light.Easy.Web.Cable.Domain.Model;
    using Microsoft.Extensions.Caching.StackExchangeRedis;
    using Newtonsoft.Json;
    using StackExchange.Redis;

    public class CableTester : TesterBase
    {
        public CableTester() : base("cable") { }

        public override async Task Run()
        {
            var cache = new Cache(new RedisCache(new RedisCacheOptions()
            {
                ConfigurationOptions = new ConfigurationOptions()
                {
                    AbortOnConnectFail = false,
                    SyncTimeout = 3000,
                    EndPoints = { { ContainerContext.Current.Configuration.Global.Cache.Connection.Url } }
                }
            }
            ));

            CableBrandService brand = new CableBrandService(new BrandApiService(null), new StoreWebService(), cache);

            string s = System.IO.File.ReadAllText(System.IO.Path.Combine(this.path, "temp\\cable.contractSummary.json"));
            Light.Easy.Web.Cable.Domain.Model.OrderBase sum = JsonConvert.DeserializeObject<Light.Easy.Web.Cable.Domain.Model.OrderBase>(s);


            var op = new OperationContext()
            {
                principal = EasyPrincipal.ForDemo()
            };

            var portfolio = await brand.GetPortfolioAsync(op);

            op.model = new Light.Easy.Domain.Shared.Models.Address()
            {
                zip = "66113",
                street = "Schillstr.",
                nr = "3",
                city = "Saarbrücken"
            };

            var address = brand.GetAddress(op);

            op.model = new OrderDTO()
            {
                selections =
                        new Tree<Light.Easy.Domain.Shared.Models.Selections.Selection>(new Light.Easy.Domain.Shared.Models.Selections.Selection
                        { id = "root", name = "root" },
                                new Tree<Light.Easy.Domain.Shared.Models.Selections.Selection>(new Light.Easy.Domain.Shared.Models.Selections.Selection
                                { id = "kip-100", name = "Red Internet & Phone 100 Cable" },
                                    new Tree<Light.Easy.Domain.Shared.Models.Selections.Selection>(new Light.Easy.Domain.Shared.Models.Selections.Selection
                                    { id = "homebox", name = "HomeBox Fritz!Box 6490" },
                                        new Tree<Light.Easy.Domain.Shared.Models.Selections.Selection>(new Light.Easy.Domain.Shared.Models.Selections.Selection
                                        { id = "option-premium-2mon", name = "HD Premium Cable" }),
                                        new Tree<Light.Easy.Domain.Shared.Models.Selections.Selection>(new Light.Easy.Domain.Shared.Models.Selections.Selection
                                        { id = "mobile-euro-flat", name = "Mobile & Euro-Flat" })))),
                customer = new CustomerDTO()
                {
                    salutation = Light.Easy.Domain.Common.Enums.ESalutation.male,
                    firstname = "Jon",
                    surname = "Bon Jovi",
                    email = "dummy@avarto.de",
                    birthday = new System.DateTime(1977, 2, 19),
                    mobilePhone = new Tel()
                    {
                        type = Light.Easy.Domain.Common.Enums.ETelType.mobile,
                        prefix = "0173",
                        number = "8520029",
                        callBackTime = "11:11"
                    },
                    address = new Light.Easy.Domain.Shared.Models.Address()
                    {
                        zip = "38448",
                        city = "Wolfsburg",
                        street = "Bartenslebenring",
                        district = "Tiergartenbreite",
                        nr = "11",
                        id = "4622098"
                    },
                    billing = new OrderBilling()
                    {
                        billingAddress = new PersonAddress()
                        {
                            person = new Light.Easy.Domain.Shared.Models.Person()
                            {
                                salutation = Light.Easy.Domain.Common.Enums.ESalutation.male,
                                firstname = "Jon",
                                surname = "Bon Jovi"
                            },
                            address = new Light.Easy.Domain.Shared.Models.Address()
                            {
                                zip = "38448",
                                city = "Wolfsburg",
                                street = "Bartenslebenring",
                                district = "Tiergartenbreite",
                                nr = "11",
                                id = "4622098"
                            }
                        },
                        accountHolder = new PersonAddress()
                        {
                            person = new Light.Easy.Domain.Shared.Models.Person()
                            {
                                salutation = Light.Easy.Domain.Common.Enums.ESalutation.male,
                                firstname = "Jon",
                                surname = "Bon Jovi"
                            },
                            address = new Light.Easy.Domain.Shared.Models.Address()
                            {
                                zip = "38448",
                                city = "Wolfsburg",
                                street = "Bartenslebenring",
                                district = "Tiergartenbreite",
                                nr = "11",
                                id = "4622098"
                            },
                            email = "dummy@avarto.de"
                        },
                        payment = new Light.Easy.Domain.Shared.Models.Payment()
                        {
                            iban = "DE02700100800030876808",

                        }
                    },
                    delivery = new OrderDelivery()
                    {
                        deliveryDate = new System.DateTime(2021, 2, 21),
                        person = new Light.Easy.Domain.Shared.Models.Person()
                        {
                            salutation = Light.Easy.Domain.Common.Enums.ESalutation.male,
                            firstname = "Jon",
                            surname = "Bon Jovi"
                        },
                        address = new Light.Easy.Domain.Shared.Models.Address()
                        {
                            zip = "38448",
                            city = "Wolfsburg",
                            street = "Bartenslebenring",
                            district = "Tiergartenbreite",
                            nr = "11",
                            id = "4622098"
                        }
                    }
                },
                supportData = sum.order
            };

            var cs = brand.ContractSummary(op);
        }
    }
}
