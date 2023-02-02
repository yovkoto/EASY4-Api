namespace Light.Easy.Cable.BusinessLogic.Profiles
{
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Cable.Domain.Request;
    using Light.Easy.Cable.Domain.Response;
    using Light.Easy.Domain.Common;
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
    using static Light.Easy.Cable.Domain.Model.OrderBase;
    using static Light.Easy.Domain.Common.Constants;

    public class KabelOrderHelper
    {
        private static ApiPortfolio CablePortfolio;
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
                                            zipcode = process.Customer.Address.Zip,
                                            city = process.Customer.Address.City,
                                            street = process.Customer.Address.Street,
                                            houseNumber = process.Customer.Address.Nr,
                                            houseNumberExtra = string.IsNullOrEmpty(process.Customer.Address.Nre) ? null : process.Customer.Address.Nre,
                                            district = string.IsNullOrEmpty(process.Customer.Address.District) ? Defaults.NA : process.Customer.Address.District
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
                                            zipcode = process.Customer.Address.Zip,
                                            city = process.Customer.Address.City,
                                            street = process.Customer.Address.Street,
                                            houseNumber = process.Customer.Address.Nr,
                                            houseNumberExtra = string.IsNullOrEmpty(process.Customer.Address.Nre) ? null : process.Customer.Address.Nre,
                                            district = string.IsNullOrEmpty(process.Customer.Address.District) ? Defaults.NA : process.Customer.Address.District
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
            if (process.Customer.Delivery.tel.type == ETelType.mobile)
                order.order.cable.Private.customer.person.phoneNumbers.mobilePhoneNumber =
                    new MobilePhoneNumber()
                    {
                        areaCode = process.Customer.Delivery.tel.prefix.CheckLeadingZero(),
                        extension = process.Customer.Delivery.tel.number
                    };
            else
                order.order.cable.Private.customer.person.phoneNumbers.privatePhoneNumber =
                    new MobilePhoneNumber()
                    {
                        areaCode = process.Customer.Delivery.tel.prefix.CheckLeadingZero(),
                        extension = process.Customer.Delivery.tel.number
                    };

            order.order.cable.Private.customer.delivery.deliveryAddress = new OrderBase.DeliveryAddress()
            {
                name = process.Customer.DeliveryType == EActionAddressType.differentAddress ?
                new Name()
                {
                    salutation = process.Customer.Delivery.person.Salutation == ESalutation.male ? Constants.SalutationDe.Mr : Constants.SalutationDe.Mrs,
                    firstName = process.Customer.Delivery.person.Firstname,
                    lastName = process.Customer.Delivery.person.Surname
                } :
                 new Name()
                 {
                     salutation = process.Customer.Salutation == ESalutation.male ? Constants.SalutationDe.Mr : Constants.SalutationDe.Mrs,
                     firstName = process.Customer.Firstname,
                     lastName = process.Customer.Surname
                 }
                ,
                postalAddress = process.Orders[0].DeliveryType == EActionAddressType.differentAddress ?
                    new PostalAddress()
                    {
                        zipcode = process.Customer.Delivery.address.Zip,
                        city = process.Customer.Delivery.address.City,
                        street = process.Customer.Delivery.address.Street,
                        houseNumber = process.Customer.Delivery.address.Nr,
                        houseNumberExtra = string.IsNullOrEmpty(process.Customer.Delivery.address.Nre) ? null : process.Customer.Delivery.address.Nre,
                        district = String.IsNullOrEmpty(process.Customer.Delivery.address.District) ? Defaults.NA : process.Customer.Delivery.address.District
                    }
                    : new PostalAddress()
                    {
                        zipcode = process.Customer.Address.Zip,
                        city = process.Customer.Address.City,
                        street = process.Customer.Address.Street,
                        houseNumber = process.Customer.Address.Nr,
                        houseNumberExtra = string.IsNullOrEmpty(process.Customer.Address.Nre) ? null : process.Customer.Address.Nre,
                        district = string.IsNullOrEmpty(process.Customer.Address.District) ? Defaults.NA : process.Customer.Address.District
                    }
            };
        }

        public static void PrepareOrderSelectionPortfolio(OrderBase order, ProcessDTO process, AvailabilityResponse availability)
        {
            var sel = process.Orders[0].Selection; // in kabel always one order

            var prods = availability.products.Where(x => sel.Children.Select(y => y.Id).Contains(x.productId)).ToList();

            //unity part fix later
            //bool unityProduct = false;
            //int? unitySalesID = null;
            //prods.ForEach(x =>
            //{
            //    if (x.businessUnitId.Contains("UME"))
            //    {
            //        unityProduct = true;
            //        unitySalesID = int.Parse(this.appContext.user.UnitySalesId);
            //    }
            //});

            if (prods == null)
            {
                throw new TrustlightException(Light.Easy.Domain.Common.Constants.ErrorCodes.Container.Cable.ServiceAddressProductMissing, "Tarif nicht buchbar");
            }

            foreach (var p in prods)
            {
                order.order.cable.Private.selection.portfolio.Add(
                        new Light.Easy.Cable.Domain.Model.OrderBase.Portfolio()
                        {
                            metaname = p.productId,
                            selected = "user",
                            available = true,
                            prices = availability.products.Where(x => x.productId == p.productId).First().prices
                        });
            }

            ApplyElements(order, process, availability);
        }
        public static AvailabilityResponse CheckAvailabilityPut(ProcessDTO process, ICableService cableService, OperationContextTyped<ProcessDTO> contextTyped)
        {
            var portfolio = cableService.GetPortfolio(new OperationContext());
            CablePortfolio = portfolio;
            var pprod = GetProducts(process.Orders[0].Selection, portfolio); // in kabel always 1 order
            var answerAvailability = new AvailabilityResponse();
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
                    portfolio = new Domain.Model.Portfolio()
                    {
                        cable = pprod
                    }
                }
            };
         
            var req = new AvailabilityPutRequest(process.Customer.Address.AddressId, JsonConvert.SerializeObject(model));
            req.Operation = oc;
            oc.Model = req;

            var res = cableService.PutAvailability(oc);

            //do try catch throw error etc
            if (res != null && res.Raw != null)
            {
                var availabilityPutResponse = JsonConvert.DeserializeObject<AvailabilityPutResponse>(res.Raw);

                answerAvailability.products = availabilityPutResponse.selection.portfolio.cable
                          .Select(x => new Light.Easy.Cable.Domain.Model.Element()
                          {
                              productId = x.id,
                              prices = x.prices,
                              available = x.available,
                              elements = x.elements,
                              selected = x.selected,
                              businessUnitId = x.businessUnitId,
                              productCode = x.productCode,
                              isAllowedByPreconditions = x.isAllowedByPreconditions
                          }).ToList();

                answerAvailability.products.ForEach(x =>
                {
                    if(x.productId == "kip-100")
                    {
                        var test = 1;
                    }
                    var portfolioProduct = portfolio.portfolio.cable.Where(p => p.id == x.productId).First();

                    ApplyTypes(portfolioProduct, x.elements);
                });
            }
            return answerAvailability;
        }

        public static void ApplyElements(OrderBase order, ProcessDTO process, AvailabilityResponse availability)
        {
            var sel = process.Orders[0].Selection;
            var pp = GetProducts(sel, CablePortfolio);

            Reset(pp);

            foreach (var p in pp)
            {
                var avp = availability.products.Where(x => x.productId == p.id).First();

                order.order.cable.Private.selection.portfolio.First(x => x.metaname == p.id).elements = p.elements;

                var selTree = sel.Children.Where(x => x.Id == p.id).First();

                List<string> services = new List<string>();
                Tree.GetAllPaths(services, null, selTree.Children, 0);

                if (process.Orders[0].ActivationType == EActivationType.portDefault)
                {
                    ApplyPortation(process, services, order.order.cable.Private.selection, false);
                }
                else
                {
                    ApplyActivation(services);
                }

                foreach (var svc in services)
                {
                    SelectElement(order.order.cable.Private.selection.portfolio, avp, svc.Split('/').ToList());
                }
            }
        }

        public static List<PortfolioProduct> GetProducts(Tree model, ApiPortfolio portfolio)
        {
            var ids = model.Children.Select(x => x.Id).ToList();
            var pp = portfolio.portfolio.cable.Where(x => ids.Contains(x.id))
                .Select(x => x)
                .ToList();

            return pp;
        }
        static void Reset(List<PortfolioProduct> products)
        {
            foreach (var p in products)
                ResetElements(p.elements);
        }
        static void ResetElements(List<Light.Easy.Cable.Domain.Model.OrderBase.Element> elements)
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

        static void ApplySelection(List<Light.Easy.Cable.Domain.Model.OrderBase.Element> target,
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

        static void SelectElement(List<Light.Easy.Cable.Domain.Model.OrderBase.Portfolio> options,
            Light.Easy.Cable.Domain.Model.Element productAvailability,
            List<string> path)
        {

            var el = productAvailability.elements;
            Light.Easy.Cable.Domain.Model.OrderBase.Element element = null;

            for (int i = 0; i < path.Count; i++)
            {
                var e = el.Where(x => x.metaname == path[i]).FirstOrDefault();

                if (e != null)
                {
                    if (i == path.Count - 1)
                    {
                        element = e;
                    }
                    else
                    {
                        el = e.elements;
                    }
                }
            }

            //the first is the selected product itself
            var op = options.Where(x => x.metaname == productAvailability.productId).First().elements;
            for (int i = 0; i < path.Count; i++)
            {
                var o = op.Where(x => x.metaname == path[i]).FirstOrDefault();

                // wegen rufnummerneuvergab in TV - solve it somehow smarter
                if (o == null)
                    continue;

                if (element != null)
                {
                    if (i == path.Count - 1)
                    {
                        o.prices = element.prices.Cast<OrderBase.Price>().ToList();
                        o.selected = "user";
                    }
                    else
                    {
                        op = o.elements.Cast<OrderBase.Element>().ToList();
                    }
                }
            }
        }

        static void ApplyTypes(object parent, List<OrderBase.Element> elements)
        {
            foreach (var e in elements)
            {
                OrderBase.Element el = null;
                if (parent.GetType() == typeof(PortfolioProduct))
                {
                    var pp = parent as PortfolioProduct;
                    el = pp.elements.Where(x => x.metaname == e.metaname).FirstOrDefault();
                }
                else
                {
                    var ee = parent as OrderBase.Element;
                    el = ee.elements.Where(x => x.metaname == e.metaname).FirstOrDefault();
                }

                if (el != null)
                {
                    e.type = el.GetelementType();
                    e.properties = el.properties;

                }

                if (e.elements != null)
                {
                    ApplyTypes(e, e.elements);
                }
            }
        }

        static void ApplyActivation(
          List<string> elementsForBooking)
        {
            elementsForBooking.Remove("rufnummernneuvergabe");
            elementsForBooking.Remove("rufnummernmitnahme-1");
            elementsForBooking.Remove("rufnummernmitnahme-x");
            elementsForBooking.Remove("rufnummernmitnahme-f");

            if (!elementsForBooking.Contains("rufnummernneuvergabe"))
                elementsForBooking.Add("rufnummernneuvergabe");
        }

       static void ApplyPortation(
            ProcessDTO proc,
            List<string> elementsForBooking,
            Light.Easy.Cable.Domain.Model.OrderBase.Selection selection, bool unityProduct)
        {
            elementsForBooking.Remove("rufnummernneuvergabe");
            elementsForBooking.Remove("rufnummernmitnahme-1");
            elementsForBooking.Remove("rufnummernmitnahme-x");
            elementsForBooking.Remove("rufnummernmitnahme-f");
            var order = proc.Orders[0];

            if (proc.Orders[0].Mnp.PortingAmount == EPortingNumberAmount.single)
            {
                if (!elementsForBooking.Contains("rufnummernmitnahme-1"))
                    elementsForBooking.Add("rufnummernmitnahme-1");
            }
            else if (proc.Orders[0].Mnp.PortingAmount == EPortingNumberAmount.multiple)
            {
                if (!elementsForBooking.Contains("rufnummernmitnahme-x"))
                    elementsForBooking.Add("rufnummernmitnahme-x");
            }
            else
            {
                if (!elementsForBooking.Contains("rufnummernmitnahme-f"))
                    elementsForBooking.Add("rufnummernmitnahme-f");
            }

            if ((proc.Orders[0].Mnp.PortingAmount == EPortingNumberAmount.later || (proc.Orders[0].Mnp.Provider == "DEU.VFDE" || proc.Orders[0].Mnp.Provider == "DEU.DTAG")) && unityProduct)
            {
                selection.numberPorting = new NumberPorting()
                {
                    handDataInLater = new HandDataInLater()
                    {
                        endOfTermMode = new EndOfTermMode()
                        {
                            endTerm = ((ECablePortationType)2).ToString()
                        }
                    }
                };
            }
            else
            {
                selection.numberPorting = new NumberPorting()
                {
                    portingInformation = new PortingInformation()
                    {
                        cancelCarrierContract = true,
                        endOfTermMode = new EndOfTermMode()
                        {
                            endTerm = ((ECablePortationType)order.Mnp.PortingType).ToString(),
                            endDate = ((int)order.Mnp.PortingType) == ((int)ECablePortationType.EndDate) ? order.Mnp.PortingDate?.ToString(Format.DateISO) : null
                        },
                        carrierIdentification = new CarrierIdentification()
                    }
                };

                selection.numberPorting.portingInformation.portingNumbers = new PortingNumbers()
                {
                    phoneNumbers = new PhoneNumber()
                    {
                        areaCode = proc.Customer.Delivery.tel.prefix.CheckLeadingZero(),
                        extensions = new List<string>()
                    }
                };

                if (proc.Orders[0].Mnp.PortingAmount == EPortingNumberAmount.later)
                {
                    selection.numberPorting.handDataInLater = new HandDataInLater()
                    {
                        carrier = proc.Orders[0].Mnp.Provider
                    };

                    selection.numberPorting.cancelContractWithoutPorting = new CancelContractWithoutPorting()
                    {
                        carrierIdentification = new CarrierIdentification() { },
                        endOfTermMode = new EndOfTermMode()
                        {
                            endTerm = ((ECablePortationType)order.Mnp.PortingType).ToString(),
                            endDate = ((int)order.Mnp.PortingType) == ((int)ECablePortationType.EndDate) ? order.Mnp.PortingType.ToString(Defaults.DefaultDateFormatIso) : null
                        }
                    };
                }
                else
                {
                    var msisdns = order.Config.Msisdn.Split(Defaults.DefaultListSeparator[0]);

                    foreach (var m in msisdns)
                    {
                        var sa = m.Split('-');

                        selection.numberPorting.portingInformation.portingNumbers.phoneNumbers.areaCode = sa[0].CheckLeadingZero();
                        selection.numberPorting.portingInformation.portingNumbers.phoneNumbers.extensions.Add(sa[1]);
                    }
                }

                if (proc.Orders[0].Mnp.Provider == "DEU.VFDE")
                {
                    var cid = new CarrierIdentificationData()
                    {
                        carrierCustomerId = proc.Orders[0].Mnp.CustomerNumber,
                        identificationPhoneNumber = new PhoneNumber()
                        {
                            areaCode = proc.Customer.Delivery.tel.prefix.CheckLeadingZero(), //sa[0],
                            extension = proc.Customer.Delivery.tel.number //sa[1]
                        }
                    };

                    if (proc.Orders[0].Mnp.PortingAmount == EPortingNumberAmount.later)
                        selection.numberPorting.cancelContractWithoutPorting.carrierIdentification.vodafone = cid;
                    else
                    {
                        cid.identificationPhoneNumber = new PhoneNumber()
                        {
                            areaCode = selection.numberPorting.portingInformation.portingNumbers.phoneNumbers.areaCode.CheckLeadingZero(),
                            extension = selection.numberPorting.portingInformation.portingNumbers.phoneNumbers.extensions.First()
                        };

                        selection.numberPorting.portingInformation.carrierIdentification.vodafone = cid;
                    }
                }
                else
                {
                    var cid = new CarrierIdentificationData()
                    {
                        carrier = proc.Orders[0].Mnp.Provider,
                        identificationPhoneNumber = new PhoneNumber()
                        {
                            areaCode = proc.Customer.Delivery.tel.prefix.CheckLeadingZero(), //sa[0],
                            extension = proc.Customer.Delivery.tel.number //sa[1]
                        }
                    };

                    if (proc.Orders[0].Mnp.PortingAmount == EPortingNumberAmount.later)
                        selection.numberPorting.cancelContractWithoutPorting.carrierIdentification.other = cid;
                    else
                    {
                        cid.identificationPhoneNumber = new PhoneNumber()
                        {
                            areaCode = selection.numberPorting.portingInformation.portingNumbers.phoneNumbers.areaCode.CheckLeadingZero(),
                            extension = selection.numberPorting.portingInformation.portingNumbers.phoneNumbers.extensions.First()
                        };

                        selection.numberPorting.portingInformation.carrierIdentification.other = cid;
                    }
                }

                if (proc.Customer.DeviantOwner == EActionDeviantOwnerType.knownOwner)
                {
                    selection.numberPorting.portingInformation.subscriber = new PortingSubscriber()
                    {
                        alternativeSubscriber = new Subscriber()
                        {
                            name = new Name()
                            {
                                salutation = proc.Orders[0].Mnp.AccessOwner.person.Salutation == ESalutation.male ? SalutationDe.Mr : SalutationDe.Mrs,
                                firstName = proc.Orders[0].Mnp.AccessOwner.person.Firstname,
                                lastName = proc.Orders[0].Mnp.AccessOwner.person.Surname
                            },
                            address = new PostalAddress()
                            {
                                zipcode = proc.Orders[0].Mnp.AccessOwner.address.Zip,
                                city = proc.Orders[0].Mnp.AccessOwner.address.City,
                                street = proc.Orders[0].Mnp.AccessOwner.address.Street,
                                houseNumber = proc.Orders[0].Mnp.AccessOwner.address.Nr,
                                houseNumberExtra = String.IsNullOrEmpty(proc.Orders[0].Mnp.AccessOwner.address.Nre) ? null : proc.Orders[0].Mnp.AccessOwner.address.Nre
                            }
                        }
                    };
                }
            }
        }
    }
}
