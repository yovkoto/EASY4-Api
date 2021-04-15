namespace DemoData
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Selections;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Otelo.Domain;
    using System;
    using System.Collections.Generic;
    using static Light.Easy.Domain.Common.Constants;

    public static class DemoOrder
    {
        /*
            [09.03 17:25] Datskovskiy, Jan, Vodafone DE (External)
            491740334073 Test123 
            491740334074 Test123 
            491740334079 Test123 
            491740334081 wxo12345 
        */

        /*
            Otelo Postpaid
            491620041382-491620041399
            1111
 
            Otelo Prepaid
            4915110000350-4915110000355
            491701234588-491701234599
            1111
         */

        public static Address AddressMyCologne => new Address() {
            street = "Vogelsanger Str.",
            nr = "126",
            zip = "50823",
            city = "Köln"
        };

        public static Address AddressMagmaInt => new Address()
        {
            street = "Ferdinand-Braun-Platz",
            nr = "1",
            zip = "40549",
            city = "Düsseldorf"
        };

        public static CustomerLogin OteloLoginPrepaid => new CustomerLogin
        {
            username = "491723120289",
            password = "wxo12345",
            type = Light.Easy.Domain.Common.Enums.ECustomerLoginType.password
        };

        public static CustomerLogin OteloLoginPostpaid1 => new CustomerLogin
        {
            username = "491723688338",
            password = "wxo12345",
            type = Light.Easy.Domain.Common.Enums.ECustomerLoginType.password
        };

        public static CustomerLogin OteloLoginPostpaid2 => new CustomerLogin
        {
            username = "491723120289",
            password = "wxo12345",
            type = Light.Easy.Domain.Common.Enums.ECustomerLoginType.password
        };

        public static CustomerLogin OteloLoginPostpaidVVL => new CustomerLogin
        {
            username = "491740334122",
            password = "gizmo08",
            type = Light.Easy.Domain.Common.Enums.ECustomerLoginType.password
        };

        public static MnpDTO BelatedMnp => new MnpDTO() { 
            customer = new CustomerDTO() { 
                firstname = "CNE",
                surname = "Vodafone",
                birthday = new DateTime(1980,12,21)
            },
            provider = "D1",
            network = "CELL_Cellway",
            portingConsent = true
        };

        public static CustomerDTO CustomerExisting => new CustomerDTO()
        {
            address = AddressMyCologne,
            birthday = new DateTime(1976, 12, 21),
            password = "Wxo+12345",
            email = "dummy@avarto.de",
            firstname = "Fach",
            surname = "Handel",
            consent = new Light.Easy.Domain.Shared.Models.OrderConsent()
            {
                advertising = true,
                contractTerms = true,
                shareData = true
            },
            payment = new Light.Easy.Domain.Shared.Models.Payment()
            {
                type = Light.Easy.Domain.Common.Enums.EPaymentType.bank,
                iban = "DE02700100800030876808",
                owner = "Fach Handel"
            },
            ident = new Light.Easy.Domain.Shared.Models.Identification()
            {
                authority = "Bonn",
                number = "1234567891",
                medium = "IDC",
                nationality = "DEU"
            }
        };

        public static ContractDTO ContractExistingPostpaid => new ContractDTO() { 
            msisdn = "491723120289"
        };

        public static ContractDTO ContractExistingPostpaidVVL => new ContractDTO()
        {
            msisdn = "491740334122"
        };

        public static CustomerDTO CustomerBnt => new CustomerDTO()
        {
            address = AddressMyCologne,
            birthday = new DateTime(1976, 12, 21),
            password = "Wxo+12345",
            email = "dummy@avarto.de",
            firstname = "Fach",
            surname = "Handel",
            consent = new Light.Easy.Domain.Shared.Models.OrderConsent()
            {
                advertising = true,
                contractTerms = true,
                shareData = true
            },
            payment = new Light.Easy.Domain.Shared.Models.Payment()
            {
                type = Light.Easy.Domain.Common.Enums.EPaymentType.bank,
                iban = "DE02700100800030876808",
                owner = "Fach Handel"
            },
            ident = new Light.Easy.Domain.Shared.Models.Identification()
            {
                authority = "Bonn",
                number = "1234567891",
                medium = "IDC",
                nationality = "DEU"
            }
        };

        public static CustomerDTO CustomerBntInt => new CustomerDTO()
        {
            address = AddressMagmaInt,
            birthday = new DateTime(1976, 12, 21),
            password = "Wxo+12345",
            email = "dummy@avarto.de",
            firstname = "CNE",
            surname = "Vodafone",
            consent = new Light.Easy.Domain.Shared.Models.OrderConsent()
            {
                advertising = true,
                contractTerms = true,
                shareData = true
            },
            payment = new Light.Easy.Domain.Shared.Models.Payment()
            {
                type = Light.Easy.Domain.Common.Enums.EPaymentType.bank,
                iban = "DE02700100800030876808",
                owner = "CNE Vodafone"
            },
            ident = new Light.Easy.Domain.Shared.Models.Identification()
            {
                authority = "Bonn",
                number = "1234567891",
                medium = "IDC",
                nationality = "DEU"
            }
        };

        public static OrderDTO OteloOrderBelated => new OrderDTO()
        {
            activationType = Light.Easy.Domain.Common.Enums.EActivationType.belatedPorting,
            activationDate = DateTime.Now,
            created = DateTime.Now,
            selections =
               ((Func<Tree<Selection>>)(() =>
               {
                   var root = new Tree<Selection>(new Selection());
                   {
                       var node0 = root.AddChild(new Selection
                       { id = "5" });
                       {
                           var node1 = node0.AddChild(new Selection
                           { id = HardwareClasses.items[0].id });

                           node1.AddChild(new Selection() { id = "3030631" });
                       }
                   }
                   return root;
               }))()
        };

        public static OrderDTO OteloOrderTariffChange => new OrderDTO()
        {
            activationType = Light.Easy.Domain.Common.Enums.EActivationType.existingCustomer,
            activationDate = DateTime.Now,
            created = DateTime.Now,
            selections =
               ((Func<Tree<Selection>>)(() =>
               {
                   var root = new Tree<Selection>(new Selection());
                   {
                       var node0 = root.AddChild(new Selection
                       { id = "4" });
                       {
                           var node1 = node0.AddChild(new Selection
                           { id = HardwareClasses.items[4].id });

                           node1.AddChild(new Selection() { id = "3030631" });
                       }
                   }
                   return root;
               }))()
        };

        public static OrderDTO OteloOrderTariffOptions => new OrderDTO()
        {
            activationType = Light.Easy.Domain.Common.Enums.EActivationType.bookService,
            activationDate = DateTime.Now,
            created = DateTime.Now,
            selections =
               ((Func<Tree<Selection>>)(() =>
               {
                   var root = new Tree<Selection>(new Selection() { id = "root" });
                   root.AddChild(new Selection() { id = "3031131" });
                   //root.AddChild(new Selection() { id = "3030631" });
                   return root;
               }))()
        };
        
        public static OrderDTO OteloOrderPrepaidBnt => new OrderDTO()
        {
            config = new OrderConfigDTO()
            {
                msisdn = "4915110000367",
                activationCode = "1111",
            },
            activationType = Light.Easy.Domain.Common.Enums.EActivationType.actDefault,
            activationDate = DateTime.Now,
            created = DateTime.Now,
            customer = CustomerBntInt,
            selections =
           ((Func<Tree<Selection>>)(() =>
           {
               var root = new Tree<Selection>(new Selection());
               {
                   var node0 = root.AddChild(new Selection
                   { id = "8" });
               }
               return root;
           }))()
        };

        public static OrderDTO OteloOrderBnt => new OrderDTO() {
            id = Guid.NewGuid(),
            config = new OrderConfigDTO()
            {
                msisdn = "491620041035", //"491620041382",
                activationCode = "1111",
            },
            activationType = Light.Easy.Domain.Common.Enums.EActivationType.actDefault,
            activationDate = DateTime.Now,
            created = DateTime.Now,
            customer = CustomerBntInt,
            selections = 
                   ((Func<Tree<Selection>>)(() =>
                   {
                           var root = new Tree<Selection>(new Selection());
                           {
                               var node0 = root.AddChild(new Selection
                               { id = "55" });
                               {
                                   node0.AddChild(new Selection
                                   { id = HardwareClasses.items[0].id, name = "Sub " });
                               }
                           }
                           return root;
                       }))()
        };

        public static OrderDTO OteloOrderBntMnp => new OrderDTO()
        {
            mnp = new MnpDTO()
            {
                provider = "ALPH_Alphatel",
                network = "O2",
                differentCustomer = false,
                customer = CustomerBntInt,
                portingDateType = Light.Easy.Domain.Common.Enums.EPortingDateType.AS_SOON_AS_POSSIBLE 
            },
            config = new OrderConfigDTO()
            {
                msisdn = "491775000488"
            },
            customer = CustomerBntInt,
            activationType = Light.Easy.Domain.Common.Enums.EActivationType.portDefault,
            activationDate = DateTime.Now,
            created = DateTime.Now,
            selections =
                       ((Func<Tree<Selection>>)(() =>
                       {
                           var root = new Tree<Selection>(new Selection());
                           {
                               var node0 = root.AddChild(new Selection
                               { id = "55" });
                               {
                                   node0.AddChild(new Selection
                                   { id = HardwareClasses.items[0].id, name = "Sub " });
                               }
                           }
                           return root;
                       }))()
        };

        public static OrderDTO CableOrderBnt
        {
            get
            {
                return new OrderDTO()
                {
                    brandId = BrandKeys.Cable,
                    activationType = Light.Easy.Domain.Common.Enums.EActivationType.actDefault,
                    activationDate = DateTime.Now,
                    created = DateTime.Now,
                    selections =
                       ((Func<Tree<Selection>>)(() =>
                       {
                           var root = new Tree<Selection>(new Selection());
                           {
                               var node0 = root.AddChild(new Selection
                               { id = "kip100" });
                               {
                                   var node1 = node0.AddChild(new Selection
                                   { id = "homebox", name = "HomeBox Fritz!Box 6490" });
                                   {
                                       node1.AddChild(new Selection() { id = "option-premium-2mon" });
                                       node1.AddChild(new Selection() { id = "mobile-euro-flat" });
                                   }
                               }
                           }
                           return root;
                       }))()
                };
            }
        }

        public static ContractDTO OteloContract => new ContractDTO()
        {
            contractId = "111111",
            created = DateTime.Now,
            bookedProduct = new ProductDTO()
            {
                id = "3",
                hardware = new List<HardwareDTO>() {
                            new HardwareDTO() {
                                id = "SIM",
                                options = new List<OptionDTO>() {
                                    new OptionDTO() { id = "mutli" },
                                    new OptionDTO() { id = "home" }
                                }
                            }
                        }
            },
            bookableProducts = new List<ProductDTO>() {
                         new ProductDTO() {
                            id = "31",
                            hardware = new List<HardwareDTO>() {
                                new HardwareDTO() {
                                    id = "SIM",
                                    options = new List<OptionDTO>() {
                                        new OptionDTO() { id = "mutli" },
                                        new OptionDTO() { id = "home" }
                                    }
                                }
                            }
                        },
                        new ProductDTO() {
                            id = "32",
                            hardware = new List<HardwareDTO>() {
                                new HardwareDTO() {
                                    id = "SIM",
                                    options = new List<OptionDTO>() {
                                        new OptionDTO() { id = "mutli" },
                                        new OptionDTO() { id = "home" }
                                    }
                                }
                            }
                        },
                    }
        };

        public static ProcessDTO OteloBntProcess => new ProcessDTO()
        {
            id = Guid.NewGuid(),
            orders = new List<OrderDTO>()
                    {
                        DemoOrder.OteloOrderBnt, 
                        //DemoOrder.OteloOrderBntMnp,
                        //DemoOrder.OteloOrderPrepaidBnt,
                    },
            creator = "9999999-004",
            created = DateTime.Now,
            customer = DemoOrder.CustomerBnt
        };

        public static ProcessDTO CableBntProcess
        {
            get
            {
                return new ProcessDTO()
                {
                    orders = new List<OrderDTO>()
                    {
                        DemoOrder.CableOrderBnt
                    },
                    creator = "9999999-004",
                    created = DateTime.Now,
                    customer = DemoOrder.CustomerBnt
                };
            }
        }

        public static ProcessDTO OteloBntMnpProcess => new ProcessDTO();

        public static ProcessDTO OteloExistingProcess
        {
            get
            {
                ProcessDTO p = new ProcessDTO()
                {
                    customer = DemoOrder.CustomerBnt,
                    creator = "9999999-006",
                    created = DateTime.Now,
                };

                p.customer.contracts = new List<ContractDTO>() {
                    DemoOrder.OteloContract
                };

                return p;
            }
        }
    }
}
