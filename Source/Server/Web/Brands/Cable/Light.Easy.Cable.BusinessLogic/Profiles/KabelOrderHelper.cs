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
                        order.marketingPermissions.Granted.Add("advertisement");
                    }

                    if (process.Customer.Consent.ShareData)
                    {
                        order.marketingPermissions.Granted.Add("dataExchange");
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
                    Cable = new OrderBase.Cable()
                    {
                        vendorIdentification = new OrderBase.VendorIdentification()
                        {
                            vendorVpkn = principal.VPKN,
                            salesId = null //based on unity product fix this!!!!
                        },
                        Private = new OrderBase.Private()
                        {
                            Customer = new OrderBase.Customer()
                            {
                                addressId = process.Customer.Address.AddressId,
                                person = new OrderBase.Person()
                                {
                                    Name = new OrderBase.Name()
                                    {
                                        salutation = process.Customer.Salutation == ESalutation.male ? SalutationDe.Mr : SalutationDe.Mrs,
                                        firstName = process.Customer.Firstname,
                                        lastName = process.Customer.Surname
                                    },
                                    Email = process.Customer.Email,
                                    Birthday = process.Customer.Birthday?.ToString(Defaults.DefaultDateFormatIso),
                                    PhoneNumbers = new OrderBase.PhoneNumbers()
                                    {
                                        CallBackTime = process.Customer.Delivery.CallbackTime == String.Empty || process.Customer.Delivery.CallbackTime == "0:0" ? "No Time for Call" : process.Customer.Delivery.CallbackTime
                                    }
                                },
                                billing = new OrderBase.Billing()
                                {
                                    BillingAddress = new OrderBase.BillingAddress()
                                    {
                                        Name = new OrderBase.Name()
                                        {
                                            salutation = process.Customer.Salutation == ESalutation.male ? SalutationDe.Mr : SalutationDe.Mrs,
                                            firstName = process.Customer.Firstname,
                                            lastName = process.Customer.Surname
                                        },
                                        Address = Domain.Model.Address.FromBase(process.Customer.Address),
                                        // 2023-05-18 sm
                                        //new OrderBase.Address()
                                        //{
                                        //    Zipcode = process.Customer.Address.Zip,
                                        //    City = process.Customer.Address.City,
                                        //    Street = process.Customer.Address.Street,
                                        //    HouseNumber = process.Customer.Address.Nr,
                                        //    HouseNumberExtra = string.IsNullOrEmpty(process.Customer.Address.Nre) ? null : process.Customer.Address.Nre,
                                        //    District = string.IsNullOrEmpty(process.Customer.Address.District) ? Defaults.NA : process.Customer.Address.District
                                        //}
                                    },
                                    AccountHolder = new OrderBase.AccountHolder()
                                    {
                                        Name = new OrderBase.Name()
                                        {
                                            salutation = process.Customer.Salutation == ESalutation.male ? SalutationDe.Mr : SalutationDe.Mrs,
                                            firstName = process.Customer.Firstname,
                                            lastName = process.Customer.Surname
                                        },
                                        Address = Domain.Model.Address.FromBase(process.Customer.Address),
                                        // 2023-05-18 sm
                                        //new OrderBase.Address()
                                        //{
                                        //    Zipcode = process.Customer.Address.Zip,
                                        //    City = process.Customer.Address.City,
                                        //    Street = process.Customer.Address.Street,
                                        //    HouseNumber = process.Customer.Address.Nr,
                                        //    HouseNumberExtra = string.IsNullOrEmpty(process.Customer.Address.Nre) ? null : process.Customer.Address.Nre,
                                        //    District = string.IsNullOrEmpty(process.Customer.Address.District) ? Defaults.NA : process.Customer.Address.District
                                        //},
                                        Email = process.Customer.Email
                                    },
                                    Payment = new OrderBase.Payment()
                                    {
                                        Iban = process.Customer.Payment.iban,
                                        MandateType = Enum.GetName(typeof(Easy.Domain.Common.Enums.EBillMediumType), Easy.Domain.Common.Enums.EBillMediumType.PAPER)
                                    }
                                },
                                delivery = new OrderBase.Delivery()
                                {
                                    DeliveryDate = process.Customer.Delivery.DeliveryDate?.ToString(Defaults.DefaultDateFormatIso)
                                }
                            },
                            Selection = new OrderBase.Selection()
                            {
                                Portfolio = new List<OrderBase.Portfolio>() { }
                            }
                        }
                    },
                    Agreements = new OrderBase.Agreements()
                    {
                        ReadAgb = true,
                        ContractSummary = null
                    }
                },
                marketingPermissions = new OrderBase.MarketingPermissions()
                {
                    Version = 4,
                    Granted = new List<string>()
                }
            };

            return orderBase;
        }

        public static void ApplyDeliveryInfo(OrderBase order, ProcessDTO process)
        {
            if (process.Customer.Delivery.Tel.type == ETelType.mobile)
                order.order.Cable.Private.Customer.person.PhoneNumbers.MobilePhoneNumber =
                    new MobilePhoneNumber()
                    {
                        AreaCode = process.Customer.Delivery.Tel.prefix.CheckLeadingZero(),
                        Extension = process.Customer.Delivery.Tel.number
                    };
            else
                order.order.Cable.Private.Customer.person.PhoneNumbers.PrivatePhoneNumber =
                    new MobilePhoneNumber()
                    {
                        AreaCode = process.Customer.Delivery.Tel.prefix.CheckLeadingZero(),
                        Extension = process.Customer.Delivery.Tel.number
                    };

            order.order.Cable.Private.Customer.delivery.DeliveryAddress = new OrderBase.DeliveryAddress()
            {
                Name = process.Customer.DeliveryType == EActionAddressType.differentAddress ?
                new Name()
                {
                    salutation = process.Customer.Delivery.Person.Salutation == ESalutation.male ? Constants.SalutationDe.Mr : Constants.SalutationDe.Mrs,
                    firstName = process.Customer.Delivery.Person.Firstname,
                    lastName = process.Customer.Delivery.Person.Surname
                } :
                 new Name()
                 {
                     salutation = process.Customer.Salutation == ESalutation.male ? Constants.SalutationDe.Mr : Constants.SalutationDe.Mrs,
                     firstName = process.Customer.Firstname,
                     lastName = process.Customer.Surname
                 }
                ,
                PostalAddress = process.Orders[0].DeliveryType == EActionAddressType.differentAddress ? Domain.Model.Address.FromBase(process.Customer.Delivery.Address) : Domain.Model.Address.FromBase(process.Customer.Address)
                    // 2023-05-18 sm
                    //new Domain.Model.Address()
                    //{
                    //    zipcode = process.Customer.Delivery.Address.Zip,
                    //    city = process.Customer.Delivery.Address.City,
                    //    street = process.Customer.Delivery.Address.Street,
                    //    houseNumber = process.Customer.Delivery.Address.Nr,
                    //    houseNumberExtra = string.IsNullOrEmpty(process.Customer.Delivery.Address.Nre) ? null : process.Customer.Delivery.Address.Nre,
                    //    district = String.IsNullOrEmpty(process.Customer.Delivery.Address.District) ? Defaults.NA : process.Customer.Delivery.Address.District
                    //}
                    //: new Domain.Model.Address()
                    //{
                    //    zipcode = process.Customer.Address.Zip,
                    //    city = process.Customer.Address.City,
                    //    street = process.Customer.Address.Street,
                    //    houseNumber = process.Customer.Address.Nr,
                    //    houseNumberExtra = string.IsNullOrEmpty(process.Customer.Address.Nre) ? null : process.Customer.Address.Nre,
                    //    district = string.IsNullOrEmpty(process.Customer.Address.District) ? Defaults.NA : process.Customer.Address.District
                    //}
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
                order.order.Cable.Private.Selection.Portfolio.Add(
                        new Light.Easy.Cable.Domain.Model.OrderBase.Portfolio()
                        {
                            Metaname = p.productId,
                            Selected = Constants.Properties.User,
                            Available = true,
                            Prices = availability.products.Where(x => x.productId == p.productId).First().prices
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
                pp.selected = Constants.Properties.User;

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

                order.order.Cable.Private.Selection.Portfolio.First(x => x.Metaname == p.id).Elements = p.elements;

                var selTree = sel.Children.Where(x => x.Id == p.id).First();

                List<string> services = new List<string>();

                Tree.GetAllPaths(services, null, selTree.Children, 0);

                if (process.Orders[0].ActivationType == EActivationType.portDefault)
                {
                    ApplyPortation(process, services, order.order.Cable.Private.Selection, false);
                }
                else
                {
                    ApplyActivation(services);
                }

                foreach (var svc in services)
                {
                    SelectElement(order.order.Cable.Private.Selection.Portfolio, avp, svc.Split('/').ToList());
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
                e.Selected = Constants.Properties.No;

                if (e.Elements != null && e.Elements.Count > 0)
                {
                    ResetElements(e.Elements);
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

                np.Add(e.Metaname);

                var t = Tree.FindPath(model.Children[0], np);

                if (t != null)
                {
                    e.Selected = Constants.Properties.User;

                    if (e.Elements != null)
                    {
                        foreach (var c in e.Elements)
                        {
                            ApplySelection(e.Elements, model, np);
                        }
                    }
                }
            }
        }

        static void SelectElement(List<Light.Easy.Cable.Domain.Model.OrderBase.Portfolio> options,
            Domain.Model.Element productAvailability,
            List<string> path)
        {

            var el = productAvailability.elements;
            Light.Easy.Cable.Domain.Model.OrderBase.Element element = null;

            for (int i = 0; i < path.Count; i++)
            {
                var e = el.Where(x => x.Metaname == path[i]).FirstOrDefault();

                if (e != null)
                {
                    if (i == path.Count - 1)
                    {
                        element = e;
                    }
                    else
                    {
                        el = e.Elements;
                    }
                }
            }

            //the first is the selected product itself
            var op = options.Where(x => x.Metaname == productAvailability.productId).First().Elements;

            for (int i = 0; i < path.Count; i++)
            {
                var o = op.Where(x => x.Metaname == path[i]).FirstOrDefault();

                // wegen rufnummerneuvergab in TV - solve it somehow smarter
                if (o == null)
                    continue;

                if (element != null)
                {
                    if (i == path.Count - 1)
                    {
                        o.Prices = element.Prices.Cast<OrderBase.Price>().ToList();
                        o.Selected = Constants.Properties.User;
                    }
                    else
                    {
                        op = o.Elements.Cast<OrderBase.Element>().ToList();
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
                    el = pp.elements.Where(x => x.Metaname == e.Metaname).FirstOrDefault();
                }
                else
                {
                    var ee = parent as OrderBase.Element;
                    el = ee.Elements.Where(x => x.Metaname == e.Metaname).FirstOrDefault();
                }

                if (el != null)
                {
                    e.Type = el.GetelementType();
                    e.Properties = el.Properties;

                }

                if (e.Elements != null)
                {
                    ApplyTypes(e, e.Elements);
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
            OrderBase.Selection selection,
            bool unityProduct)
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
                selection.NumberPorting = new NumberPorting()
                {
                    HandDataInLater = new HandDataInLater()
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
                selection.NumberPorting = new NumberPorting()
                {
                    PortingInformation = new PortingInformation()
                    {
                        cancelCarrierContract = true,
                        endOfTermMode = new EndOfTermMode()
                        {
                            endTerm = ((ECablePortationType)order.Mnp.PortingType).ToString(),

                            endDate = ((int)order.Mnp.PortingType) == ((int)ECablePortationType.EndDate) ? order.Mnp.PortingDate?.ToString(Defaults.DefaultDateFormatIso) : null
                        },
                        carrierIdentification = new CarrierIdentification()
                    }
                };

                selection.NumberPorting.PortingInformation.portingNumbers = new PortingNumbers()
                {
                    phoneNumbers = new PhoneNumber()
                    {
                        areaCode = proc.Customer.Delivery.Tel.prefix.CheckLeadingZero(),
                        extensions = new List<string>()
                    }
                };

                if (proc.Orders[0].Mnp.PortingAmount == EPortingNumberAmount.later)
                {
                    selection.NumberPorting.HandDataInLater = new HandDataInLater()
                    {
                        carrier = proc.Orders[0].Mnp.Provider
                    };

                    selection.NumberPorting.CancelContractWithoutPorting = new CancelContractWithoutPorting()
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

                        selection.NumberPorting.PortingInformation.portingNumbers.phoneNumbers.areaCode = sa[0].CheckLeadingZero();

                        selection.NumberPorting.PortingInformation.portingNumbers.phoneNumbers.extensions.Add(sa[1]);
                    }
                }

                if (proc.Orders[0].Mnp.Provider == "DEU.VFDE")
                {
                    var cid = new CarrierIdentificationData()
                    {
                        carrierCustomerId = proc.Orders[0].Mnp.CustomerNumber,
                        identificationPhoneNumber = new PhoneNumber()
                        {
                            areaCode = proc.Customer.Delivery.Tel.prefix.CheckLeadingZero(),
                            extension = proc.Customer.Delivery.Tel.number
                        }
                    };

                    if (proc.Orders[0].Mnp.PortingAmount == EPortingNumberAmount.later)
                        selection.NumberPorting.CancelContractWithoutPorting.carrierIdentification.vodafone = cid;
                    else
                    {
                        cid.identificationPhoneNumber = new PhoneNumber()
                        {
                            areaCode = selection.NumberPorting.PortingInformation.portingNumbers.phoneNumbers.areaCode.CheckLeadingZero(),
                            extension = selection.NumberPorting.PortingInformation.portingNumbers.phoneNumbers.extensions.First()
                        };

                        selection.NumberPorting.PortingInformation.carrierIdentification.vodafone = cid;
                    }
                }
                else
                {
                    var cid = new CarrierIdentificationData()
                    {
                        carrier = proc.Orders[0].Mnp.Provider,
                        identificationPhoneNumber = new PhoneNumber()
                        {
                            areaCode = proc.Customer.Delivery.Tel.prefix.CheckLeadingZero(),
                            extension = proc.Customer.Delivery.Tel.number
                        }
                    };

                    if (proc.Orders[0].Mnp.PortingAmount == EPortingNumberAmount.later)
                        selection.NumberPorting.CancelContractWithoutPorting.carrierIdentification.other = cid;
                    else
                    {
                        cid.identificationPhoneNumber = new PhoneNumber()
                        {
                            areaCode = selection.NumberPorting.PortingInformation.portingNumbers.phoneNumbers.areaCode.CheckLeadingZero(),
                            extension = selection.NumberPorting.PortingInformation.portingNumbers.phoneNumbers.extensions.First()
                        };

                        selection.NumberPorting.PortingInformation.carrierIdentification.other = cid;
                    }
                }

                if (proc.Customer.DeviantOwner == EActionDeviantOwnerType.knownOwner)
                {
                    selection.NumberPorting.PortingInformation.subscriber = new PortingSubscriber()
                    {
                        AlternativeSubscriber = new Subscriber()
                        {
                            Name = new Name()
                            {
                                salutation = proc.Orders[0].Mnp.AccessOwner.Person.Salutation == ESalutation.male ? SalutationDe.Mr : SalutationDe.Mrs,
                                firstName = proc.Orders[0].Mnp.AccessOwner.Person.Firstname,
                                lastName = proc.Orders[0].Mnp.AccessOwner.Person.Surname
                            },
                            Address = Domain.Model.Address.FromBase(proc.Orders[0].Mnp.AccessOwner.Address)
                            //new PostalAddress()
                            //{
                            //    zipcode = proc.Orders[0].Mnp.AccessOwner.Address.Zip,
                            //    city = proc.Orders[0].Mnp.AccessOwner.Address.City,
                            //    street = proc.Orders[0].Mnp.AccessOwner.Address.Street,
                            //    houseNumber = proc.Orders[0].Mnp.AccessOwner.Address.Nr,
                            //    houseNumberExtra = String.IsNullOrEmpty(proc.Orders[0].Mnp.AccessOwner.Address.Nre) ? null : proc.Orders[0].Mnp.AccessOwner.Address.Nre
                            //}
                        }
                    };
                }
            }
        }
    }
}
