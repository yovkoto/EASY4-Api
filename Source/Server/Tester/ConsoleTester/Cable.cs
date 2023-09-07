namespace ConsoleTester
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using AutoMapper;
    using DemoData;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Newtonsoft.Json;

    public class CableTester : TesterBase
    {
        private readonly IBus bus;
        private readonly ICableService cableService;

        public CableTester(IMapper mapper, IBus bus, ICableService cableService)
            : base("cable", mapper)
        {
            this.bus = bus;
            this.cableService = cableService;
        }

        public override async Task Run()
        {
            // var cache = new ConsoleCache(new RedisCache(new RedisCacheOptions()
            // {
            //     ConfigurationOptions = new ConfigurationOptions()
            //     {
            //         AbortOnConnectFail = true,
            //         SyncTimeout = 7_000,
            //         EndPoints = { { ContainerContext.Current.Configuration.Global.Cache.Connection.Url } }
            //     }
            // }
            // ));

            // CableBrandService brand = new CableBrandService(new BrandApiService(bus, null), new StoreWebService(), );
            string s = System.IO.File.ReadAllText(System.IO.Path.Combine(this.path, "Data\\cable.contractSummary.json"));
            Light.Easy.Cable.Domain.Model.OrderBase sum = JsonConvert.DeserializeObject<Light.Easy.Cable.Domain.Model.OrderBase>(s);

            var op = new OperationContextTyped<Address>()
            {
                Principal = EasyPrincipal.ForDemo(),
                Reaction = new OperationReaction()
                {
                    Type = EOperationResponse.Bus
                }
                //Model = new ProcessDTO()
                //{
                //    Id = Guid.NewGuid(),
                //    Orders = new List<OrderDTO>()
                //    {
                //        // DemoOrder.OteloOrderBntMnp,
                //        DemoOrder.CableOrderBnt,
                //    },
                //    Creator = "9999999-004",
                //    Created = DateTime.Now,
                //    Customer = DemoOrder.CustomerBnt
                //}
            };

            var portfolio = await this.cableService.GetPortfolioAsync(op);

            //op.model = new Address()
            //{
            //    Zip = "66113",
            //    Street = "Schillstr.",
            //    Nr = "3",
            //    City = "Saarbrücken"
            //};

            var address = this.cableService.GetAddress(op);

            //(op.Model as ProcessDTO).Orders[0] = new OrderDTO()
            //{
            //    Selections =
            //            new TreeK<Light.Easy.Domain.Shared.Models.Selections.Selection>(
            //                new Light.Easy.Domain.Shared.Models.Selections.Selection
            //                { Id = "root", Name = "root" },
            //                new TreeK<Light.Easy.Domain.Shared.Models.Selections.Selection>(
            //                        new Light.Easy.Domain.Shared.Models.Selections.Selection
            //                        { Id = "04G", Name = "Red Internet & Phone 100 Cableeee" },
            //                        new TreeK<Light.Easy.Domain.Shared.Models.Selections.Selection>(
            //                            new Light.Easy.Domain.Shared.Models.Selections.Selection
            //                            { Id = "H3B", Name = "HomeBox Fritz!Box 649000" },
            //                            new TreeK<Light.Easy.Domain.Shared.Models.Selections.Selection>(new Light.Easy.Domain.Shared.Models.Selections.Selection
            //                            { Id = "DV2:BON", Name = "HD Premium Cable" }),
            //                            new TreeK<Light.Easy.Domain.Shared.Models.Selections.Selection>(new Light.Easy.Domain.Shared.Models.Selections.Selection
            //                            { Id = "FM2:024", Name = "Mobile & Euro-Flatttt" })))),
            //    Customer = new CustomerDTO()
            //    {
            //        Salutation = Light.Easy.Domain.Common.Enums.ESalutation.male,
            //        Firstname = "Jon",
            //        Surname = "Bon Jovi",
            //        Email = "dummy@avarto.de",
            //        Birthday = new System.DateTime(1977, 2, 19),
            //        MobilePhone = new Tel()
            //        {
            //            Type = Light.Easy.Domain.Common.Enums.ETelType.mobile,
            //            Prefix = "0173",
            //            Number = "8520029",
            //            CallBackTime = "11:11"
            //        },
            //        Address = new Address()
            //        {
            //            Zip = "38448",
            //            City = "Wolfsburg",
            //            Street = "Bartenslebenring",
            //            District = "Tiergartenbreite",
            //            Nr = "11",
            //            Id = "4622098"
            //        },
            //        Billing = new OrderBilling()
            //        {
            //            billingAddress = new PersonAddress()
            //            {
            //                Person = new Person()
            //                {
            //                    Salutation = Light.Easy.Domain.Common.Enums.ESalutation.male,
            //                    Firstname = "Jon",
            //                    Surname = "Bon Jovi"
            //                },
            //                Address = new Address()
            //                {
            //                    Zip = "38448",
            //                    City = "Wolfsburg",
            //                    Street = "Bartenslebenring",
            //                    District = "Tiergartenbreite",
            //                    Nr = "11",
            //                    Id = "4622098"
            //                }
            //            },
            //            accountHolder = new PersonAddress()
            //            {
            //                Person = new Person()
            //                {
            //                    Salutation = Light.Easy.Domain.Common.Enums.ESalutation.male,
            //                    Firstname = "Jon",
            //                    Surname = "Bon Jovi"
            //                },
            //                Address = new Address()
            //                {
            //                    Zip = "38448",
            //                    City = "Wolfsburg",
            //                    Street = "Bartenslebenring",
            //                    District = "Tiergartenbreite",
            //                    Nr = "11",
            //                    Id = "4622098"
            //                },
            //                Email = "dummy@avarto.de"
            //            },
            //            payment = new PaymentDTO()
            //            {
            //                Iban = "DE02700100800030876808",
            //            }
            //        },

            //        // Delivery = new OrderDelivery()
            //        // {
            //        //    DeliveryDate = new System.DateTime(2021, 2, 21),
            //        //    Person = new Person()
            //        //    {
            //        //        Salutation = Light.Easy.Domain.Common.Enums.ESalutation.male,
            //        //        Firstname = "Jon",
            //        //        Surname = "Bon Jovi"
            //        //    },
            //        //    Address = new Address()
            //        //    {
            //        //        Zip = "38448",
            //        //        City = "Wolfsburg",
            //        //        Street = "Bartenslebenring",
            //        //        District = "Tiergartenbreite",
            //        //        Nr = "11",
            //        //        Id = "4622098"
            //        //    }
            //        // }
            //    },
            //    SupportData = sum.order
            //};
            var opJson = JsonConvert.SerializeObject(op);

            // var cs = cableService.ContractSummary(op);
        }
    }
}
