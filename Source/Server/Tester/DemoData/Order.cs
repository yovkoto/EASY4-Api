using Light.Easy.Domain.Shared.Models;
using Light.Easy.Models.DTO.Booking;
using Light.Easy.Web.Otelo.Domain;
using System;
using System.Collections.Generic;

namespace DemoData
{
    public static class DemoOrder
    {
        public static CustomerDTO CustomerBnt
        {
            get 
            {
                return new CustomerDTO()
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
            }
        }

        public static OrderDTO OteloBnt {
            get {
                return new OrderDTO()
                {
                    config = new Light.Easy.Domain.Data.DTO.OrderConfigDTO()
                    {
                        msisdn = "491620042008",
                        activationCode = "1111",
                    },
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

        public static ProcessDTO OteloBntProcess
        {
            get {
                return new ProcessDTO()
                {
                    orders = new List<OrderDTO>() 
                    { 
                        DemoOrder.OteloBnt
                    },
                    customer = DemoOrder.CustomerBnt
                };
            }
        }
    }
}
