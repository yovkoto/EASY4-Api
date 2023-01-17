namespace Light.Easy.Cable.BusinessLogic.Profiles
{
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Cable.Domain.Request;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using static Light.Easy.Domain.Common.Constants;

    public class KabelOrderHelper
    {
        public static void ApplyConsents(OrderBase order, ProcessDTO process)
        {
            if (process.Customer != null)
            {
                if (process.Customer.Consent != null)
                {
                    if (process.Customer.Consent.Advertising)
                    {
                        order.marketingPermissions.granted.Add("advertisement");
                    }

                    if (process.Customer.Consent.ShareData)
                    {
                        order.marketingPermissions.granted.Add("dataExchange");
                    }
                }
            }
        }

        public static OrderBase PrepareOrderRawFromProcessDTO(ProcessDTO process, EasyPrincipal principal)
        {
            var orderBase = new OrderBase()
            {
                order = new OrderBase.Order()
                {
                    cable = new OrderBase.Cable()
                    {
                        vendorIdentification = new OrderBase.VendorIdentification()
                        {
                            vendorVpkn = principal.VPKN,
                            salesId = null //based on unity product fix this!!!!
                        },
                        Private = new OrderBase.Private()
                        {
                            customer = new OrderBase.Customer()
                            {
                                addressId = process.Customer.Address.AddressId,
                                person = new OrderBase.Person()
                                {
                                    name = new OrderBase.Name()
                                    {
                                        salutation = process.Customer.Salutation == ESalutation.male ? SalutationDe.Mr : SalutationDe.Mrs,
                                        firstName = process.Customer.Firstname,
                                        lastName = process.Customer.Surname
                                    },
                                    email = process.Customer.Email,
                                    birthday = process.Customer.Birthday?.ToString(Format.DateISO),
                                    phoneNumbers = new OrderBase.PhoneNumbers()
                                    {
                                        callBackTime = process.Customer.Delivery.callbackTime == String.Empty || process.Customer.Delivery.callbackTime == "0:0" ? "No Time for Call" : process.Customer.Delivery.callbackTime
                                    }
                                },
                                billing = new OrderBase.Billing()
                                {
                                    billingAddress = new OrderBase.BillingAddress()
                                    {
                                        name = new OrderBase.Name()
                                        {
                                            salutation = process.Customer.Salutation == ESalutation.male ? SalutationDe.Mr : SalutationDe.Mrs,
                                            firstName = process.Customer.Firstname,
                                            lastName = process.Customer.Surname
                                        },
                                        address = new OrderBase.Address()
                                        {

                                        }
                                    },
                                    accountHolder = new OrderBase.AccountHolder()
                                    {
                                        name = new OrderBase.Name()
                                        {
                                            salutation = process.Customer.Salutation == ESalutation.male ? SalutationDe.Mr : SalutationDe.Mrs,
                                            firstName = process.Customer.Firstname,
                                            lastName = process.Customer.Surname
                                        },
                                        address = new OrderBase.Address()
                                        {

                                        },
                                        email = process.Customer.Email
                                    },
                                    payment = new OrderBase.Payment()
                                    {
                                        iban = process.Customer.Payment.iban,
                                        mandateType = Enum.GetName(typeof(Easy.Domain.Common.Enums.EBillMediumType), Easy.Domain.Common.Enums.EBillMediumType.PAPER)
                                    }
                                },
                                delivery = new OrderBase.Delivery()
                                {
                                    deliveryDate = process.Customer.Delivery.deliveryDate?.ToString(Format.DateISO)
                                }
                            },
                            selection = new OrderBase.Selection()
                            {
                                portfolio = new List<OrderBase.Portfolio>() { }
                            }
                        }
                    },
                    agreements = new OrderBase.Agreements()
                    {
                        readAgb = true,
                        contractSummary = null
                    }
                },
                marketingPermissions = new OrderBase.MarketingPermissions()
                {
                    version = 4,
                    granted = new List<string>()
                }
            };

            return orderBase;
        }

        public static void ApplyDeliveryInfo(OrderBase order, ProcessDTO process)
        {
            order.order.cable.Private.customer.person.phoneNumbers.privatePhoneNumber = new OrderBase.MobilePhoneNumber()
            {
                areaCode = process.Customer.Delivery.tel.prefix.CheckLeadingZero(),
                extension = process.Customer.Delivery.tel.number
            };

            order.order.cable.Private.customer.delivery.deliveryAddress = new OrderBase.DeliveryAddress()
            {
                name = new OrderBase.Name()
                {
                    salutation = process.Customer.Salutation == ESalutation.male ? SalutationDe.Mr : SalutationDe.Mrs,
                    firstName = process.Customer.Firstname,
                    lastName = process.Customer.Surname
                },
                postalAddress = new OrderBase.PostalAddress()
                {
                    //to do this is based on delivertype for now it does not exist!
                }
            };
        }

        public static void PrepareOrderSelectionPortfolio(OrderBase order)
        {

        }
        public static void CheckAvailabilityPut(ProcessDTO process, ICableService cableService, OperationContextTyped<ProcessDTO> contextTyped)
        {
            var portfolio = cableService.GetPortfolio(new OperationContext());
            var pprod = GetProducts(process.Orders[0].Selection, portfolio); // in kabel always 1 order
            Reset(pprod);
            foreach (var pp in pprod)
            {
                pp.selected = "user";
                ApplySelection(pp.elements, process.Orders[0].Selection, null);
            }

            OperationContext oc = new OperationContext();

            AvailabilityPutModel model = new AvailabilityPutModel()
            {
                AddressId = process.Customer.Address.AddressId,
                selection = new ApiPortfolio()
                {
                    portfolio = new Portfolio()
                    {
                        cable = pprod
                    }
                }
            };
         
            var req = new AvailabilityPutRequest(process.Customer.Address.AddressId, JsonConvert.SerializeObject(model));
            req.Operation = oc;
            oc.Model = req;

            var res = cableService.PutAvailability(oc);
            //to do use the response to prep the selction for orderdocuments

        }

        public void ApplyElements()
        {

        }

        static List<PortfolioProduct> GetProducts(Tree model, ApiPortfolio portfolio)
        {
            var ids = model.Children.Select(x => x.Id).ToList();
            var pp = portfolio.portfolio.cable.Where(x => ids.Contains(x.id))
                .Select(x => x.CloneJson<PortfolioProduct>())
                .ToList();

            return pp;
        }
        static void Reset(List<PortfolioProduct> products)
        {
            foreach (var p in products)
                ResetElements(p.elements);
        }
        static void ResetElements(List<Element> elements)
        {
            foreach (var e in elements)
            {
                e.selected = "no";

                if (e.elements != null && e.elements.Count > 0)
                {
                    ResetElements(e.elements);
                }
            }
        }

        static void ApplySelection(List<Element> target,
            Tree model,
            List<string> path)
        {
            foreach (var e in target)
            {
                var np = new List<string>();

                if (path != null)
                    np = path.Clone();

                np.Add(e.metaname);

                var t = Tree.FindPath(model.Children[0], np);

                if (t != null)
                {
                    e.selected = "user";

                    if (e.elements != null)
                    {
                        foreach (var c in e.elements)
                        {
                            ApplySelection(e.elements, model, np);
                        }
                    }
                }
            }
        }
    }
}
