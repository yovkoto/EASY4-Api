<<<<<<< HEAD
﻿using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Shared.Models;
using Light.Easy.Models.DTO.Booking;
using Light.Easy.Web.Otelo.Domain;
using System;
using System.Collections.Generic;
using static Light.Easy.Domain.Common.Constants;

namespace DemoData
=======
﻿namespace DemoData
>>>>>>> b518ee4ab1f31d693cd5f6f2d44e2c27a8af5392
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using System;
    using System.Collections.Generic;

    public static class DemoOrder
    {
        public static CustomerDTO CustomerBnt => new CustomerDTO()
        {
            address = new Light.Easy.Domain.Shared.Models.Address()
            {
                street = "Vogelsanger Str.",
                nr = "126",
                zip = "50823",
                city = "Köln"
            },
            birthday = new DateTime(1976, 12, 21),
            password = "Wxo+12345",
            email = "dummy@avarto.de",
            firstname = "Jon",
            surname = "Bovi",
            consent = new Light.Easy.Domain.Shared.Models.Consent()
            {
                advertising = true,
                contractTerms = true,
                shareData = true
            },
            payment = new Light.Easy.Domain.Shared.Models.Payment()
            {
                type = Light.Easy.Domain.Common.Enums.EPaymentType.bank,
                iban = "DE02700100800030876808",
                owner = "Jon Bovi"
            },
            ident = new Light.Easy.Domain.Shared.Models.Identification()
            {
                authority = "Bonn",
                number = "1234567891",
                medium = "IDC",
                nationality = "DEU"
            }
        };

<<<<<<< HEAD
        public static OrderDTO OteloOrderBnt {
            get {
                return new OrderDTO()
                {
                    config = new Light.Easy.Domain.Data.DTO.OrderConfigDTO()
                    {
                        msisdn = "491620042008",
                        activationCode = "1111",
                    },
                    brandId = BrandKeys.Otelo,
                    activationType = Light.Easy.Domain.Common.Enums.EActivationType.actDefault,
                    activationDate = DateTime.Now,
                    created = DateTime.Now,
                    selection = new Light.Easy.Domain.Shared.Models.Tree()
                    {
                        id = "55", // "102838211", //"55",
                        children = new List<Tree>()
                    {
                        new Tree() {
                            id = HardwareClasses.items[0].id,
                            children = new List<Tree>(){
                                new Light.Easy.Domain.Shared.Models.Tree() {
                                    id = "998531"
                                }
                            }
                        }
                    }
                    }
                };
            }
        }
=======
        public static OrderDTO OteloOrderBnt => new OrderDTO()
        {
            config = new Light.Easy.Domain.Data.DTO.OrderConfigDTO()
            {
                msisdn = "491620042008",
                activationCode = "1111",
            },
            activationType = Light.Easy.Domain.Common.Enums.EActivationType.actDefault,
            activationDate = DateTime.Now,
            created = DateTime.Now,
            selections =
                        new Tree<Selection>(new Selection
                        { id = "root", name = "root" },
                                new Tree<Selection>(new Selection
                                { id = "kip-100", name = "Red Internet & Phone 100 Cable" },
                                    new Tree<Selection>(new Selection
                                    { id = "homebox", name = "HomeBox Fritz!Box 6490" },
                                        new Tree<Selection>(new Selection
                                        { id = "option-premium-2mon", name = "HD Premium Cable" }),
                                        new Tree<Selection>(new Selection
                                        { id = "mobile-euro-flat", name = "Mobile & Euro-Flat" }))))
        };
>>>>>>> b518ee4ab1f31d693cd5f6f2d44e2c27a8af5392

        public static OrderDTO OteloOrderBntMnp => new OrderDTO()
        {
            mnp = new MnpDTO()
            {
                differentCustomer = false
            },
            activationType = Light.Easy.Domain.Common.Enums.EActivationType.portDefault,
            activationDate = DateTime.Now,
            created = DateTime.Now,
            //selection = new Light.Easy.Domain.Shared.Models.Tree()
            //{
            //    id = "55", // "102838211", //"55",
            //    children = new List<Tree>()
            //{
            //    new Tree() {
            //        id = HardwareClasses.items[0].id,
            //        children = new List<Tree>(){
            //            new Light.Easy.Domain.Shared.Models.Tree() {
            //                id = "998531"
            //            }
            //        }
            //    }
            //}
            //}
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
                    selection = new Tree()
                    {
                        id = "kip100", 
                        children = new List<Tree>()
                    {
                        new Tree() {
                            id = "homebox",
                            children = new List<Tree>(){
                                new Tree() {id = "option-premium-2mon"},
                                new Tree() {id = "mobile-euro-flat"}
                            }
                        }
                    }
                    }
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
            orders = new List<OrderDTO>()
                    {
                        DemoOrder.OteloOrderBnt
                    },
            creator = "9999999-004",
            created = DateTime.Now,
            customer = DemoOrder.CustomerBnt
        };

<<<<<<< HEAD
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

        public static ProcessDTO OteloBntMnpProcess
=======
        public static ProcessDTO OteloBntMnpProcess => new ProcessDTO()
>>>>>>> b518ee4ab1f31d693cd5f6f2d44e2c27a8af5392
        {
            orders = new List<OrderDTO>()
                    {
                        DemoOrder.OteloOrderBntMnp
                    },
            creator = "9999999-004",
            created = DateTime.Now,
            customer = DemoOrder.CustomerBnt
        };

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
