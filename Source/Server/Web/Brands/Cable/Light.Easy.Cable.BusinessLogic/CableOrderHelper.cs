namespace Light.Easy.Cable.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Cable.Domain.Request;
    using Light.Easy.Cable.Domain.Response;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.CheckAvailability;
    using Light.Easy.Models.DTO.Booking;
    using Newtonsoft.Json;
    using static Light.Easy.Cable.Domain.Model.OrderBase;
    using static Light.Easy.Domain.Common.Constants;
    using Price = Domain.Model.Price;

    public class CableOrderHelper
    {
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

        public static void ApplyVendor(
            OrderBase order,
            EasyPrincipal principal,
            bool isUnityMedia)
        {
            order.order.Cable.vendorIdentification = new VendorIdentification()
            {
                VendorVpkn = principal.VPKN,
                SalesId = isUnityMedia ? (int?)int.Parse(principal.UnitySalesId) : null
            };
        }

        /// <summary>
        /// Will initiate the contractSummary for the order with hardcoded TRUE and the process.id as id
        /// </summary>
        /// <param name="order"></param>
        /// <param name="process"></param>
        public static void AppllyContractSummary(OrderBase order, ProcessDTO process)
        {
            order.order.Agreements.ReadAgb = true;
            order.order.Agreements.ContractSummary = new ContractSummary()
            {
                ReadContractSummary = true,
                ContractSummaryId = process.Id.ToString()
            };
        }

        public static OrderBase Prepare(
            ProcessDTO process,
            EasyPrincipal principal)
        {
            var orderBase = new OrderBase()
            {
                order = new OrderBase.Order()
                {
                    Cable = new OrderBase.Cable()
                    {
                        Private = new OrderBase.Private()
                        {
                            Customer = new OrderBase.Customer()
                            {
                                AddressId = process.Customer.Address.AddressId,
                                Person = new OrderBase.Person()
                                {
                                    Name = OrderBase.Name.FromPerson(process.Customer),
                                    Email = process.Customer.Email,
                                    Birthday = process.Customer.Birthday?.ToString(Defaults.DefaultDateFormatIso),
                                    PhoneNumbers = new OrderBase.PhoneNumbers()
                                    {
                                        CallBackTime = process.Current.DeliverySite.CallbackTime == string.Empty || process.Current.DeliverySite.CallbackTime == "0:0" ? "No Time for Call" : process.Current.DeliverySite.CallbackTime
                                    }
                                },
                                Billing = new OrderBase.Billing()
                                {
                                    BillingAddress = new OrderBase.BillingAddress()
                                    {
                                        Name = OrderBase.Name.FromPerson(process.Customer),
                                        Address = Domain.Model.Address.FromBase(process.Customer.Address)
                                    },
                                    AccountHolder = new OrderBase.AccountHolder()
                                    {
                                        Name = OrderBase.Name.FromPerson(process.Customer),
                                        Address = Domain.Model.Address.FromBase(process.Customer.Address),
                                        Email = process.Customer.Email
                                    },
                                    Payment = new OrderBase.Payment()
                                    {
                                        Iban = process.Customer.Payment.Iban,
                                        MandateType = Enum.GetName(typeof(Easy.Domain.Common.Enums.EBillMediumType), Easy.Domain.Common.Enums.EBillMediumType.PAPER)
                                    }
                                },
                                Delivery = new OrderBase.Delivery()
                                {
                                    DeliveryDate = process.Current.DeliverySite.DeliveryDate?.ToString(Defaults.DefaultDateFormatIso)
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
            if (process.Current.DeliverySite.Tel.Type == ETelType.mobile)
            {
                order.order.Cable.Private.Customer.Person.PhoneNumbers.MobilePhoneNumber =
                    new MobilePhoneNumber()
                    {
                        AreaCode = process.Current.DeliverySite.Tel.Prefix.CheckLeadingZero(),
                        Extension = process.Current.DeliverySite.Tel.Number
                    };
            }
            else
            {
                order.order.Cable.Private.Customer.Person.PhoneNumbers.PrivatePhoneNumber =
                    new MobilePhoneNumber()
                    {
                        AreaCode = process.Current.DeliverySite.Tel.Prefix.CheckLeadingZero(),
                        Extension = process.Current.DeliverySite.Tel.Number
                    };
            }

            order.order.Cable.Private.Customer.Delivery.DeliveryAddress = new OrderBase.DeliveryAddress()
            {
                Name = process.Customer.DeliveryType == EActionAddressType.differentAddress ?
                new Name()
                {
                    Salutation = process.Current.DeliverySite.Person.Salutation == ESalutation.male ? Constants.SalutationDe.Mr : Constants.SalutationDe.Mrs,
                    FirstName = process.Current.DeliverySite.Person.Firstname,
                    LastName = process.Current.DeliverySite.Person.Surname
                }
                :
                 new Name()
                 {
                     Salutation = process.Customer.Salutation == ESalutation.male ? Constants.SalutationDe.Mr : Constants.SalutationDe.Mrs,
                     FirstName = process.Customer.Firstname,
                     LastName = process.Customer.Surname
                 },
                PostalAddress = process.Current.DeliveryType == EActionAddressType.differentAddress ? Domain.Model.Address.FromBase(process.Current.DeliverySite.Address) : Domain.Model.Address.FromBase(process.Customer.Address)
            };
        }

        public static void PrepareOrderSelectionPortfolio(
            OrderBase order,
            ProcessDTO process,
            Domain.Response.AvailabilityResponse availability,
            ApiPortfolio portfolio)
        {
            var sel = process.Current.Selection;

            var prods = availability.products.Where(x => sel.Children.Select(y => y.Id).Contains(x.productId)).ToList();

            if (prods == null)
            {
                throw new EasyException(Light.Easy.Domain.Common.Constants.ErrorCodes.Container.Cable.ServiceAddressProductMissing);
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

            ApplyElements(order, process, availability, portfolio);
        }

        public static Easy.Domain.Messaging.Responses.AvailabilityResponse AvailabilityGet(
            ICableService cableService,
            ApiPortfolio portfolio,
            string addressId)
        {
            if (string.IsNullOrEmpty(addressId))
            {
                throw new EasyException(ErrorCodes.Container.Cable.AddressIdMissing);
            }

            OperationContext oc = new OperationContext() { Model = new AvailabilityGetRequest(addressId) };

            var res = cableService.GetAvailability(oc);

            var result = new Easy.Domain.Messaging.Responses.AvailabilityResponse();

            if (res?.Raw == null)
            {
                return result;
            }

            var availabilityGetResponse = JsonConvert.DeserializeObject<AvailabilityPutResponse>(res.Raw);

            var brand = new AvailabilityBrand(BrandKeys.Cable)
            {
                Products = new List<AvailabilityProduct>(),
                Status = ERequestStatus.Done
            };

            availabilityGetResponse.Selection.Portfolio.Cable.ForEach(x =>
            {
                var portfolioProduct = portfolio.Portfolio.Cable.First(p => p.Id == x.Id);

                ApplyTypes(portfolioProduct, x.Elements);
            });

            brand.Products = availabilityGetResponse.Selection.Portfolio.Cable
                .Select(x =>
                {
                    var prices = x.Prices.Select(price => new Price
                    {
                        amount = price.Amount,
                        billingFrequency = price.BillingFrequency,
                        periodEnd = price.PeriodEnd,
                        periodStart = price.PeriodStart
                    }).ToList();

                    var properties = new Dictionary<string, object>
                    {
                        ["prices"] = prices,
                        ["excludes"] = x.Excludes,
                        ["properties"] = x.Properties
                    };

                    return new AvailabilityProduct
                    {
                        Id = x.Id,
                        Mandatory = x.Mandatory,
                        Selected = x.Selected,
                        BusinessUnitId = x.BusinessUnitId,
                        ProductCode = x.ProductCode,
                        IsAllowedByPreconditions = x.IsAllowedByPreconditions,
                        Properties = properties,
                        Elements = x.GetBusElements()
                    };
                }).ToList();

            result.Collect(brand);

            return result;
        }

        public static Domain.Response.AvailabilityResponse SyncAvailability(
            ProcessDTO process,
            ICableService cableService,
            ApiPortfolio portfolio)
        {
            var pprod = GetProducts(process.Current.Selection, portfolio);

            var answerAvailability = new Domain.Response.AvailabilityResponse();

            Reset(pprod);

            foreach (var pp in pprod)
            {
                pp.Selected = Constants.Properties.User;

                ApplySelection(pp.Elements, process.Current.Selection, null);
            }

            OperationContext oc = new OperationContext();

            AvailabilityPutModel model = new AvailabilityPutModel()
            {
                AddressId = process.Customer.Address.AddressId,
                selection = new ApiPortfolio()
                {
                    Portfolio = new Domain.Model.Portfolio()
                    {
                        Cable = pprod
                    }
                }
            };

            var req = new AvailabilityPutRequest(process.Customer.Address.AddressId, JsonConvert.SerializeObject(model));

            req.Operation = oc;

            oc.Model = req;

            var res = cableService.PutAvailability(oc);

            // do try catch throw error etc
            if (res != null && res.Raw != null)
            {
                var availabilityPutResponse = JsonConvert.DeserializeObject<AvailabilityPutResponse>(res.Raw);

                answerAvailability.products = availabilityPutResponse.Selection.Portfolio.Cable
                          .Select(x => new Domain.Model.Element()
                          {
                              productId = x.Id,
                              prices = x.Prices,
                              available = x.Available,
                              elements = x.Elements,
                              selected = x.Selected,
                              businessUnitId = x.BusinessUnitId,
                              productCode = x.ProductCode,
                              isAllowedByPreconditions = x.IsAllowedByPreconditions
                          }).ToList();

                answerAvailability.products.ForEach(x =>
                {
                    var portfolioProduct = portfolio.Portfolio.Cable.Where(p => p.Id == x.productId).First();

                    ApplyTypes(portfolioProduct, x.elements);
                });
            }

            return answerAvailability;
        }

        public static void ApplyElements(
            OrderBase order,
            ProcessDTO process,
            Domain.Response.AvailabilityResponse availability,
            ApiPortfolio portfolio)
        {
            var sel = process.Orders[0].Selection;

            var pp = GetProducts(sel, portfolio);

            Reset(pp);

            foreach (var p in pp)
            {
                var avp = availability.products.Where(x => x.productId == p.Id).First();

                order.order.Cable.Private.Selection.Portfolio.First(x => x.Metaname == p.Id).Elements = p.Elements;

                var selTree = sel.Children.Where(x => x.Id == p.Id).First();

                List<string> services = new List<string>();

                Tree.GetAllPaths(services, null, selTree.Children, 0);

                if (process.Current.ActivationType == EActivationType.portDefault)
                {
                    ApplyPortation(process, services, order.order.Cable.Private.Selection, false);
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

            var pp = portfolio.Portfolio.Cable.Where(x => ids.Contains(x.Id))
                .Select(x => x)
                .ToList();

            return pp;
        }

        /// <summary>
        /// Will check if there is at least one unity product in the basket.
        /// </summary>
        /// <param name="model">Selected products in the UI</param>
        /// <param name="availability">Result from the availability check with curtrent basket. </param>
        /// <returns>true if one of the selected products in the basket has the unity flag in the businessUnitId. </returns>
        public static bool HasUnity(Tree model, Domain.Response.AvailabilityResponse availability) => availability.products.Where(x => x.selected == Constants.Properties.User && model.Children.Select(y => y.Id).ToList().Contains(x.productId))
                .Where(x => !string.IsNullOrEmpty(x.businessUnitId) && x.businessUnitId.StartsWith(Brands.UnityMediaKey))
                .Count() > 0;

        private static void Reset(List<PortfolioProduct> products)
        {
            foreach (var p in products)
            {
                ResetElements(p.Elements);
            }
        }

        private static void ResetElements(List<Light.Easy.Cable.Domain.Model.OrderBase.Element> elements)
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

        private static void ApplySelection(
            List<Light.Easy.Cable.Domain.Model.OrderBase.Element> target,
            Tree model,
            List<string> path)
        {
            foreach (var e in target)
            {
                var np = new List<string>();

                if (path != null)
                {
                    np = path.Clone();
                }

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

        private static void SelectElement(
            List<Light.Easy.Cable.Domain.Model.OrderBase.Portfolio> options,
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

            // the first is the selected product itself
            var op = options.Where(x => x.Metaname == productAvailability.productId).First().Elements;

            for (int i = 0; i < path.Count; i++)
            {
                var o = op.Where(x => x.Metaname == path[i]).FirstOrDefault();

                // wegen rufnummerneuvergab in TV - solve it somehow smarter
                if (o == null)
                {
                    continue;
                }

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

        private static void ApplyTypes(object parent, List<OrderBase.Element> elements)
        {
            foreach (var e in elements)
            {
                OrderBase.Element el = null;

                if (parent.GetType() == typeof(PortfolioProduct))
                {
                    var pp = parent as PortfolioProduct;
                    el = pp.Elements.Where(x => x.Metaname == e.Metaname).FirstOrDefault();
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

        private static void ApplyPortation(
            ProcessDTO proc,
            List<string> elementsForBooking,
            OrderBase.Selection selection,
            bool unityProduct)
        {
            var order = proc.Current;

            var cfg = order.Config.First();

            if ((proc.Current.PortingNumberType == EPortingNumberType.later || cfg.Provider == "DEU.VFDE" || cfg.Provider == "DEU.DTAG") && unityProduct)
            {
                selection.NumberPorting = new NumberPorting()
                {
                    HandDataInLater = new HandDataInLater()
                    {
                        endOfTermMode = new EndOfTermMode()
                        {
                            endTerm = EPortingType.HandInLater.ToString()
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
                            endTerm = ((EPortingType)order.PortingType).ToString(),

                            endDate = ((int)order.PortingType) == ((int)EPortingType.EndDate) ? cfg.PortingDate?.ToString(Defaults.DefaultDateFormatIso) : null
                        },
                        carrierIdentification = new CarrierIdentification()
                    }
                };

                if (proc.Current.PortingNumberType == EPortingNumberType.later)
                {
                    selection.NumberPorting.HandDataInLater = new HandDataInLater()
                    {
                        carrier = cfg.Provider
                    };

                    selection.NumberPorting.CancelContractWithoutPorting = new CancelContractWithoutPorting()
                    {
                        carrierIdentification = new CarrierIdentification() { },
                        endOfTermMode = new EndOfTermMode()
                        {
                            endTerm = ((EPortingType)order.PortingType).ToString(),
                            endDate = ((int)order.PortingType) == ((int)EPortingType.EndDate) ? cfg.PortingDate.Value.ToString(Defaults.DefaultDateFormatIso) : null
                        }
                    };
                }
                else
                {
                    selection.NumberPorting.PortingInformation.portingNumbers = new PortingNumbers()
                    {
                        phoneNumbers = new PhoneNumber()
                        {
                            areaCode = proc.Current.DeliverySite.Tel.Prefix.CheckLeadingZero(),
                            extensions = new List<string>()
                        }
                    };

                    foreach (var c in order.Config)
                    {
                        var sa = c.Msisdn.Split('-');

                        selection.NumberPorting.PortingInformation.portingNumbers.phoneNumbers.areaCode = sa[0].CheckLeadingZero();

                        selection.NumberPorting.PortingInformation.portingNumbers.phoneNumbers.extensions.Add(sa[1]);
                    }
                }

                if (cfg.Provider == "DEU.VFDE")
                {
                    var cid = new CarrierIdentificationData()
                    {
                        carrierCustomerId = cfg.CustomerId,
                        identificationPhoneNumber = new PhoneNumber()
                        {
                            areaCode = proc.Current.DeliverySite.Tel.Prefix.CheckLeadingZero(),
                            extension = proc.Current.DeliverySite.Tel.Number
                        }
                    };

                    if (proc.Current.PortingNumberType == EPortingNumberType.later)
                    {
                        selection.NumberPorting.CancelContractWithoutPorting.carrierIdentification.vodafone = cid;
                    }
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
                        carrier = cfg.Provider,
                        identificationPhoneNumber = new PhoneNumber()
                        {
                            areaCode = proc.Current.DeliverySite.Tel.Prefix.CheckLeadingZero(),
                            extension = proc.Current.DeliverySite.Tel.Number
                        }
                    };

                    if (proc.Current.PortingNumberType == EPortingNumberType.later)
                    {
                        selection.NumberPorting.CancelContractWithoutPorting.carrierIdentification.other = cid;
                    }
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
                                Salutation = order.MnpCustomer.Salutation == ESalutation.male ? SalutationDe.Mr : SalutationDe.Mrs,
                                FirstName = order.MnpCustomer.Firstname,
                                LastName = order.MnpCustomer.Surname
                            },
                            Address = Domain.Model.Address.FromBase(order.MnpCustomer.Address)
                        }
                    };
                }
            }
        }
    }
}
