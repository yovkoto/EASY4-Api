namespace DemoData
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Selections;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Otelo.Domain;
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

        public static Address AddressMyCologne => new Address()
        {
            Street = "Vogelsanger Str.",
            Nr = "126",
            Zip = "50823",
            City = "Köln"
        };

        public static Address AddressMagmaInt => new Address()
        {
            Street = "Ferdinand-Braun-Platz",
            Nr = "1",
            Zip = "40549",
            City = "Düsseldorf"
        };

        public static CustomerLogin OteloLoginPrepaid => new CustomerLogin
        {
            Username = "491723120289",
            Password = "wxo12345",
            Type = Light.Easy.Domain.Common.Enums.ECustomerLoginType.password
        };

        public static CustomerLogin OteloLoginPostpaid1 => new CustomerLogin
        {
            Username = "491723688338",
            Password = "wxo12345",
            Type = Light.Easy.Domain.Common.Enums.ECustomerLoginType.password
        };

        public static CustomerLogin OteloLoginPostpaid2 => new CustomerLogin
        {
            Username = "491723120289",
            Password = "wxo12345",
            Type = Light.Easy.Domain.Common.Enums.ECustomerLoginType.password
        };

        public static CustomerLogin OteloLoginPostpaidVVL => new CustomerLogin
        {
            Username = "491740334122",
            Password = "gizmo08",
            Type = Light.Easy.Domain.Common.Enums.ECustomerLoginType.password
        };

        public static OrderConfigDTO BelatedMnp => new OrderConfigDTO()
        {
            // Customer = new PersonAddressTel() {
            //    Firstname = "CNE",
            //    Surname = "Vodafone",
            //    Birthday = new DateTime(1980,12,21)
            // },
            // Provider = "D1",
            // Network = "CELL_Cellway",
            // PortingConsent = true
        };

        public static CustomerDTO CustomerExisting => new CustomerDTO()
        {
            Address = AddressMyCologne,
            Birthday = new DateTime(1976, 12, 21),
            Password = "Wxo+12345",
            Email = "dummy@avarto.de",
            Firstname = "Fach",
            Surname = "Handel",
            Consent = new Light.Easy.Domain.Shared.Models.ConsentDTO()
            {
                Advertising = true,
                ContractTerms = true,
                ShareData = true
            },
            Payment = new PaymentDTO()
            {
                Type = Light.Easy.Domain.Common.Enums.EPaymentType.bank,
                Iban = "DE02700100800030876808",
                Owner = "Fach Handel"
            },
            Identification = new Light.Easy.Domain.Shared.Models.IdentificationDTO()
            {
                Authority = "Bonn",
                Number = "1234567891",
                Medium = "IDC",
                Nationality = "DEU"
            }
        };

        public static ContractDTO ContractExistingPostpaid => new ContractDTO()
        {
            Msisdn = "491723120289"
        };

        public static ContractDTO ContractExistingPostpaidVVL => new ContractDTO()
        {
            Msisdn = "491740334122"
        };

        public static CustomerDTO CustomerBnt => new CustomerDTO()
        {
            Address = AddressMyCologne,
            Birthday = new DateTime(1976, 12, 21),
            Password = "Wxo+12345",
            Email = "dummy@avarto.de",
            Firstname = "Fach",
            Surname = "Handel",
            Consent = new Light.Easy.Domain.Shared.Models.ConsentDTO()
            {
                Advertising = true,
                ContractTerms = true,
                ShareData = true
            },
            Payment = new PaymentDTO()
            {
                Type = Light.Easy.Domain.Common.Enums.EPaymentType.bank,
                Iban = "DE02700100800030876808",
                Owner = "Fach Handel"
            },
            Identification = new Light.Easy.Domain.Shared.Models.IdentificationDTO()
            {
                Authority = "Bonn",
                Number = "1234567891",
                Medium = "IDC",
                Nationality = "DEU"
            }
        };

        public static CustomerDTO CustomerBntInt => new CustomerDTO()
        {
            Address = AddressMagmaInt,
            Birthday = new DateTime(1976, 12, 21),
            Password = "Wxo+12345",
            Email = "dummy@avarto.de",
            Firstname = "CNE",
            Surname = "Vodafone",
            Consent = new Light.Easy.Domain.Shared.Models.ConsentDTO()
            {
                Advertising = true,
                ContractTerms = true,
                ShareData = true
            },
            Payment = new PaymentDTO()
            {
                Type = Light.Easy.Domain.Common.Enums.EPaymentType.bank,
                Iban = "DE02700100800030876808",
                Owner = "CNE Vodafone"
            },
            Identification = new Light.Easy.Domain.Shared.Models.IdentificationDTO()
            {
                Authority = "Bonn",
                Number = "1234567891",
                Medium = "IDC",
                Nationality = "DEU"
            }
        };

        public static OrderDTO OteloOrderBelated => new OrderDTO()
        {
            ActivationType = Light.Easy.Domain.Common.Enums.EActivationType.belatedPorting,
            ActivationDate = DateTime.Now,
            Created = DateTime.Now,
            Selections =
               ((Func<TreeK<Selection>>)(() =>
               {
                   var root = new TreeK<Selection>(new Selection());
                   {
                       var node0 = root.AddChild(new Selection
                       { Id = "5" });
                       {
                           var node1 = node0.AddChild(new Selection
                           { Id = HardwareClasses.items[0].Id });

                           node1.AddChild(new Selection() { Id = "3030631" });
                       }
                   }

                   return root;
               }))()
        };

        public static OrderDTO OteloOrderTariffChange => new OrderDTO()
        {
            ActivationType = Light.Easy.Domain.Common.Enums.EActivationType.updateContract,
            ActivationDate = DateTime.Now,
            Created = DateTime.Now,
            Selections =
               ((Func<TreeK<Selection>>)(() =>
               {
                   var root = new TreeK<Selection>(new Selection());
                   {
                       var node0 = root.AddChild(new Selection
                       { Id = "4" });
                       {
                           var node1 = node0.AddChild(new Selection
                           { Id = HardwareClasses.items[4].Id });

                           node1.AddChild(new Selection() { Id = "3030631" });
                       }
                   }

                   return root;
               }))()
        };

        public static OrderDTO OteloOrderTariffOptions => new OrderDTO()
        {
            ActivationType = Light.Easy.Domain.Common.Enums.EActivationType.bookService,
            ActivationDate = DateTime.Now,
            Created = DateTime.Now,
            Selections =
               ((Func<TreeK<Selection>>)(() =>
               {
                   var root = new TreeK<Selection>(new Selection() { Id = "root" });
                   root.AddChild(new Selection() { Id = "3031131" });
                   // root.AddChild(new Selection() { id = "3030631" });
                   return root;
               }))()
        };

        public static OrderDTO OteloOrderPrepaidBnt => new OrderDTO()
        {
            Config = new List<OrderConfigDTO>
            {
                new OrderConfigDTO()
            {
                Msisdn = "4915110000367",
                ActivationCode = "1111",
            }
            },
            ActivationType = Light.Easy.Domain.Common.Enums.EActivationType.actDefault,
            ActivationDate = DateTime.Now,
            Created = DateTime.Now,
            Customer = CustomerBntInt,
            Selections =
           ((Func<TreeK<Selection>>)(() =>
           {
               var root = new TreeK<Selection>(new Selection());
               {
                   var node0 = root.AddChild(new Selection
                   { Id = "8" });
               }

               return root;
           }))()
        };

        public static OrderDTO OteloOrderBnt => new OrderDTO()
        {
            Id = Guid.NewGuid(),
            Config = new List<OrderConfigDTO>
            {
                new OrderConfigDTO()
            {
                Msisdn = "491620041035", // "491620041382",
                ActivationCode = "1111",
            }
            },
            ActivationType = Light.Easy.Domain.Common.Enums.EActivationType.actDefault,
            ActivationDate = DateTime.Now,
            Created = DateTime.Now,
            Customer = CustomerBntInt,
            Selection = new Tree()
            {
                Children= new List<Tree>()
                {
                    new Tree("55")
                    {
                        Children = new List<Tree>()
                        {
                            new Tree(HardwareClasses.items[0].Id)
                            {
                                Children = new List<Tree>()
                                {
                                    new Tree("3031131")
                                }
                            }
                        }
                    }
                }
            }
        };

        public static OrderDTO OteloOrderBntMnp => new OrderDTO()
        {
            Config = new List<OrderConfigDTO>
            {
                new OrderConfigDTO()
            {
                Provider = "ALPH_Alphatel",
                Network = "O2",
                // DifferentCustomer = false,
                // Customer = CustomerBntInt,
                Msisdn = "491775000488",
            }
            },
            Customer = CustomerBntInt,
            ActivationType = Light.Easy.Domain.Common.Enums.EActivationType.portDefault,
            ActivationDate = DateTime.Now,
            Created = DateTime.Now,
            Selections =
                       ((Func<TreeK<Selection>>)(() =>
                       {
                           var root = new TreeK<Selection>(new Selection());
                           {
                               var node0 = root.AddChild(new Selection
                               { Id = "55" });
                               {
                                   node0.AddChild(new Selection
                                   { Id = HardwareClasses.items[0].Id, Name = "Sub " });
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
                    BrandId = BrandKeys.Cable,
                    ActivationType = Light.Easy.Domain.Common.Enums.EActivationType.actDefault,
                    ActivationDate = DateTime.Now,
                    Created = DateTime.Now,
                    Selections =
                       ((Func<TreeK<Selection>>)(() =>
                       {
                           var root = new TreeK<Selection>(new Selection());
                           {
                               var node0 = root.AddChild(new Selection
                               { Id = "kip100" });
                               {
                                   var node1 = node0.AddChild(new Selection
                                   { Id = "homebox", Name = "HomeBox Fritz!Box 6490" });
                                   {
                                       node1.AddChild(new Selection() { Id = "option-premium-2mon" });
                                       node1.AddChild(new Selection() { Id = "mobile-euro-flat" });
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
            ContractId = "111111",
            Created = DateTime.Now,
            BookedProduct = new ProductDTO()
            {
                Id = "3",
                Hardware = new List<HardwareDTO>()
                {
                            new HardwareDTO()
                            {
                                Id = "SIM",
                                Options = new List<OptionDTO>()
                                {
                                    new OptionDTO() { Id = "mutli" },
                                    new OptionDTO() { Id = "home" }
                                }
                            }
                        }
            },
            BookableProducts = new List<ProductDTO>()
            {
                         new ProductDTO()
                        {
                            Id = "31",
                            Hardware = new List<HardwareDTO>()
                            {
                                new HardwareDTO()
                                {
                                    Id = "SIM",
                                    Options = new List<OptionDTO>()
                                    {
                                        new OptionDTO() { Id = "mutli" },
                                        new OptionDTO() { Id = "home" }
                                    }
                                }
                            }
                        },
                        new ProductDTO()
                        {
                            Id = "32",
                            Hardware = new List<HardwareDTO>()
                            {
                                new HardwareDTO()
                                {
                                    Id = "SIM",
                                    Options = new List<OptionDTO>()
                                    {
                                        new OptionDTO() { Id = "mutli" },
                                        new OptionDTO() { Id = "home" }
                                    }
                                }
                            }
                        },
                    }
        };

        public static ProcessDTO OteloBntProcess => new ProcessDTO()
        {
            Id = Guid.NewGuid(),
            Orders = new List<OrderDTO>()
                    {
                        DemoOrder.OteloOrderBnt,
                        // DemoOrder.OteloOrderBntMnp,
                        // DemoOrder.OteloOrderPrepaidBnt,
                    },
            Creator = "9999999-004",
            Created = DateTime.Now,
            Customer = DemoOrder.CustomerBnt
        };

        public static ProcessDTO CableBntProcess
        {
            get
            {
                return new ProcessDTO()
                {
                    Orders = new List<OrderDTO>()
                    {
                        DemoOrder.CableOrderBnt
                    },
                    Creator = "9999999-004",
                    Created = DateTime.Now,
                    Customer = DemoOrder.CustomerBnt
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
                    Customer = DemoOrder.CustomerBnt,
                    Creator = "9999999-006",
                    Created = DateTime.Now,
                };

                p.Customer.Contracts = new List<ContractDTO>()
                {
                    DemoOrder.OteloContract
                };

                return p;
            }
        }
    }
}
