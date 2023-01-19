namespace Light.Easy.Cable.BusinessLogic.Profiles
{
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Cable.Domain.Request;
    using Light.Easy.Cable.Domain.Response;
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
                            prices = availability.products.Where(x => x.productId == p.productId).First().prices.Cast<Light.Easy.Cable.Domain.Model.OrderBase.Price>().ToList()
                        });
            }
            //more logic down
            //ApplyElements()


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

            //do try catch throw error etc
            if (res != null && res.Raw != null)
            {
                answerAvailability = JsonConvert.DeserializeObject<AvailabilityResponse>(res.Raw);
                return answerAvailability;
            }
            return answerAvailability;
        }

        public void ApplyElements(OrderBase order, ProcessDTO process, AvailabilityResponse availability, ApiPortfolio portfolio)
        {
            var sel = process.Orders[0].Selection;
            var pp = GetProducts(sel, CablePortfolio);

            Reset(pp);

            foreach (var p in pp)
            {
                var avp = availability.products.Where(x => x.productId == p.metaname).First();

                order.order.cable.Private.selection.portfolio.First(x => x.metaname == p.metaname).elements = p.elements.Cast<OrderBase.Element>().ToList();

                var selTree = sel.Children.Where(x => x.Id == p.metaname).First();

                List<string> services = new List<string>();
                Tree.GetAllPaths(services, null, selTree.Children, 0);
               
                //very important
                //if (order.activationType == EActivationType.portDefault)
                //{
                //    this.ApplyPortation(proc, order, services, selection, unityProduct);
                //}
                //else
                //    this.ApplyActivation(proc, order, services, selection);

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

        void SelectElement(List<Light.Easy.Cable.Domain.Model.OrderBase.Portfolio> options,
           Light.Easy.Cable.Domain.Model.Element productAvailability,
           List<string> path)
        {

            var el = productAvailability.elements;
            Element element = null;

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
    }
}
