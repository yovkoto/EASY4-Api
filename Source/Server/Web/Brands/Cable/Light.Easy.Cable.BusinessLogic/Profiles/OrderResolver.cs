namespace Light.Easy.Cable.BusinessLogic.Profiles
{
    using AutoMapper;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Models.DTO.Booking;

    //class OrderResolver : ITypeConverter<OrderDTO, OrderBase>
    //{
    //    public OrderBase Convert(OrderDTO source, OrderBase destination, ResolutionContext context)
    //    {
    //        destination = new OrderBase()
    //        {
    //            order = new Order()
    //            {
    //                agreements = new Agreements() { readAgb = true },
    //                cable = new OrderCable()
    //                {
    //                    Private = new PrivateOrder()
    //                    {
    //                        customer = new Customer()
    //                        {
    //                            // addressId = "", // TODO
    //                            person = new Person()
    //                            {
    //                                name = new NameSalutation()
    //                                {
    //                                    salutation = source.Customer.Salutation == ESalutation.male ? "Herr" : "Frau",
    //                                    firstName = source.Customer.Firstname,
    //                                    lastName = source.Customer.Surname
    //                                },
    //                                email = source.Customer.Email,
    //                                birthday = source.Customer.Birthday.Value.ToString(Defaults.DefaultDateFormatIso),
    //                                phoneNumbers = new PhoneNumbers()
    //                                {
    //                                    callBackTime = source.Customer?.Delivery?.callbackTime == string.Empty || source.Customer?.Delivery?.callbackTime == "0:0" ? "No Time for Call" : source.Customer?.Delivery?.callbackTime
    //                                }
    //                            },
    //                            billing = new Billing()
    //                            {
    //                                billingAddress = new BillingAddress()
    //                                {
    //                                    name = new NameSalutation()
    //                                    {
    //                                        salutation = source.Customer.Salutation == ESalutation.male ? "Herr" : "Frau",
    //                                        firstName = source.Customer.Firstname,
    //                                        lastName = source.Customer.Surname
    //                                    },
    //                                    //address = new Address()
    //                                    //{
    //                                    //    Zip = answerAvailability.address.zip,
    //                                    //    City = answerAvailability.address.city,
    //                                    //    Street = answerAvailability.address.street,
    //                                    //    Nr = answerAvailability.address.nr,
    //                                    //    // houseNumberExtra = string.IsNullOrEmpty(answerAvailability.address.nre) ? null : answerAvailability.address.nre,
    //                                    //    District = string.IsNullOrEmpty(answerAddress.Mref) ? Defaults.NA : answerAddress.Mref
    //                                    //}
    //                                },
    //                                accountHolder = new AccountHolder()
    //                                {
    //                                    name = new NameSalutation()
    //                                    {
    //                                        salutation = source.Customer.Salutation == ESalutation.male ? "Herr" : "Frau",
    //                                        firstName = source.Customer.Firstname,
    //                                        lastName = source.Customer.Surname
    //                                    },
    //                                    address = new Address()
    //                                    {
    //                                        Zip = source.Customer.Address.Zip,
    //                                        City = source.Customer.Address.City,
    //                                        Street = source.Customer.Address.Street,
    //                                        Nr = source.Customer.Address.Nr,
    //                                        // District = string.IsNullOrEmpty(answerAddress.Mref) ? Defaults.NA : answerAddress.Mref
    //                                    },
    //                                    email = source.Customer.Email,
    //                                },
    //                                payment = new Payment()
    //                                {
    //                                    iban = source.Customer.Payment.iban,
    //                                    mandateType = "PAPER"
    //                                }
    //                            }, // billing end
    //                            delivery = new Delivery() { },

    //                        }
    //                    },
    //                    vendorIdentification = new Vendor() { vendorVpkn = "TODO", salesId = null /*TODO*/ }
    //                }
    //            }
    //        };

    //        return destination;
    //    }

    //    public OrderBase Resolve(OrderDTO source, OrderBase destination, OrderBase destMember, ResolutionContext context)
    //    {
    //        return null;
    //        /*
    //    OrderDocumentsRequestModel PrintFromActivation(
    //       ActivationProcess proc,
    //       Data.Models.ActivationOrder order,
    //       ProcessStatus status,
    //       ProcessStatus availabilityStatus)
    //    {
    //        var brandConfig = Light.Trustlight.Core.Configuration.TrustlightSettings.Current.Brands
    //            .Where(x => x.key == BrandKeys.Kabel)
    //            .First();

    //        if (proc.customer == null)
    //            proc.customer = JsonConvert.DeserializeObject<ActivationCustomer>(proc.model);

    //        if (string.IsNullOrEmpty(proc.customer.address.nre))
    //        {
    //            proc.customer.address.nre = null;
    //        }

    //        var sel = this.GetSelection(order);

    //        var stepAvailability = availabilityStatus.steps
    //            .Where(x => x.brandKey == this.key && x.type == ERequestType.checkAvailability).First();
    //        var stepAddress = availabilityStatus.steps
    //            .Where(x => x.brandKey == this.key && x.type == ERequestType.serviceAddress).First();
    //        var answerAddress = JsonConvert.DeserializeObject<AnswerInfo>(stepAddress.message);
    //        var answerAvailability = JsonConvert.DeserializeObject<Brand.Models.json.cable.AvailabilityResponseJson>(stepAvailability.message);

    //        var prods = answerAvailability.products.Where(x => sel.children.Select(y => y.id).Contains(x.productId)).ToList();

    //        bool unityProduct = false;
    //        int? unitySalesID = null;


    //        prods.ForEach(x =>
    //        {
    //            if (x.businessUnitId.Contains("UME"))
    //            {
    //                unityProduct = true;
    //                unitySalesID = int.Parse(this.appContext.user.UnitySalesId);
    //            }
    //        });


    //        if (prods == null)
    //        {
    //            throw new TrustlightException(Errors.Api.ServiceAddressProductMissing, "Tarif nicht buchbar");
    //        }

    //        OrderDocumentsRequestModel m = new OrderDocumentsRequestModel()
    //        {
    //            method = HttpMethod.Post,
    //            Current = new OrderRootDocumentsResponse()
    //            {
    //                order = new OrderOptions()
    //                {
    //                    cable = new CableOptions()
    //                    {
    //                        vendorIdentification = new VendorOptions() { vendorVpkn = this.appContext.user.vpkn, salesId = (unityProduct ? unitySalesID : null) },
    //                        Private = new PrivateOptions()
    //                        {
    //                            customer = new CustomerOptions()
    //                            {
    //                                addressId = answerAddress.Id,
    //                                person = new PersonOptions()
    //                                {
    //                                    name = new NameOptions()
    //                                    {
    //                                        salutation = proc.customer.salutation == ESalutation.mr ? EAnrede.Herr.ToString() : EAnrede.Frau.ToString(),
    //                                        firstName = proc.customer.firstname,
    //                                        lastName = proc.customer.surname
    //                                    },
    //                                    email = proc.customer.email,
    //                                    birthday = proc.customer.birthday.ToString(Defaults.DefaultDateFormatIso),
    //                                    phoneNumbers = new PhoneNumbersOptions()
    //                                    {
    //                                        callBackTime = proc.customer.delivery.callbackTime == String.Empty || proc.customer.delivery.callbackTime == "0:0" ? "No Time for Call" : proc.customer.delivery.callbackTime
    //                                    },
    //                                },
    //                                billing = new BillingOptions()
    //                                {
    //                                    billingAddress = new BillingAddressOptions()
    //                                    {
    //                                        name = new NameOptions()
    //                                        {
    //                                            salutation = proc.customer.salutation == ESalutation.mr ? EAnrede.Herr.ToString() : EAnrede.Frau.ToString(),
    //                                            firstName = proc.customer.firstname,
    //                                            lastName = proc.customer.surname
    //                                        },
    //                                        address = new AddressOptions()
    //                                        {
    //                                            zipcode = answerAvailability.address.zip,
    //                                            city = answerAvailability.address.city,
    //                                            street = answerAvailability.address.street,
    //                                            houseNumber = answerAvailability.address.nr,
    //                                            houseNumberExtra = string.IsNullOrEmpty(answerAvailability.address.nre) ? null : answerAvailability.address.nre,
    //                                            district = string.IsNullOrEmpty(answerAddress.Mref) ? Defaults.NA : answerAddress.Mref
    //                                        }
    //                                    },
    //                                    accountHolder = new AccountHolderOptions()
    //                                    {
    //                                        name = new NameOptions()
    //                                        {
    //                                            salutation = proc.customer.salutation == ESalutation.mr ? EAnrede.Herr.ToString() : EAnrede.Frau.ToString(),
    //                                            firstName = proc.customer.firstname,
    //                                            lastName = proc.customer.surname
    //                                        },
    //                                        address = new AddressOptions()
    //                                        {
    //                                            zipcode = proc.customer.address.zip,
    //                                            city = proc.customer.address.city,
    //                                            street = proc.customer.address.street,
    //                                            houseNumber = proc.customer.address.nr,
    //                                            district = string.IsNullOrEmpty(answerAddress.Mref) ? Defaults.NA : answerAddress.Mref
    //                                        },
    //                                        email = proc.customer.email,
    //                                    },
    //                                    payment = new PaymentOptions()
    //                                    {
    //                                        iban = proc.customer.payment.iban,
    //                                        mandateType = EMandateType.PAPER.ToString(),
    //                                    }
    //                                },
    //                                delivery = new DeliveryOptions()
    //                                {
    //                                    deliveryDate = proc.customer.delivery.deliveryDate.ToString(Defaults.DefaultDateFormatIso)
    //                                }
    //                            },
    //                            selection = new SelectionOptions()
    //                            {
    //                                portfolio = new List<ElementsOptions>() { }
    //                            }
    //                        }
    //                    },
    //                    agreements = new AgreementsOptions()
    //                    {
    //                        readAgb = true,
    //                        contractSummary = Light.Trustlight.Core.Configuration.TrustlightSettings.Current.AppMode == Trustlight.Core.Configuration.ETrustlightAppMode.Production ? null : new ContractSummary()
    //                        {
    //                            readContractSummary = true,
    //                            contractSummaryId = Guid.NewGuid().ToString()
    //                        }
    //                    }
    //                }
    //            }
    //        };

    //        foreach (var p in prods)
    //            m.Current.order.cable.Private.selection.portfolio.Add(
    //                    new ElementsOptions()
    //                    {
    //                        metaname = p.productId,
    //                        selected = Wrapper.ElementSelected,
    //                        available = true,
    //                        prices = answerAvailability.products.Where(x => x.productId == p.productId).First().prices,
    //                    });

    //        ApplyElements(proc, order, m.Current.order.cable.Private.selection, answerAvailability);

    //        if (proc.customer.delivery.tel.telType == ETelType.mobile)
    //            m.Current.order.cable.Private.customer.person.phoneNumbers.mobilePhoneNumber =
    //                new PhoneNumber()
    //                {
    //                    areaCode = proc.customer.delivery.tel.prefix.CheckLeadingZero(),
    //                    extension = proc.customer.delivery.tel.number
    //                };
    //        else
    //            m.Current.order.cable.Private.customer.person.phoneNumbers.privatePhoneNumber =
    //                new PhoneNumber()
    //                {
    //                    areaCode = proc.customer.delivery.tel.prefix.CheckLeadingZero(),
    //                    extension = proc.customer.delivery.tel.number
    //                };

    //        m.Current.order.cable.Private.customer.delivery.deliveryAddress = new DeliveryAddressOptions()
    //        {
    //            name = proc.customer.deliveryType == EActionAddressType.differentAddress ?
    //            new NameOptions()
    //            {
    //                salutation = proc.customer.delivery.person.salutation == ESalutation.mr ? EAnrede.Herr.ToString() : EAnrede.Frau.ToString(),
    //                firstName = proc.customer.delivery.person.firstname,
    //                lastName = proc.customer.delivery.person.surname
    //            } :
    //             new NameOptions()
    //             {
    //                 salutation = proc.customer.salutation == ESalutation.mr ? EAnrede.Herr.ToString() : EAnrede.Frau.ToString(),
    //                 firstName = proc.customer.firstname,
    //                 lastName = proc.customer.surname
    //             }
    //            ,
    //            postalAddress = proc.customer.deliveryType == EActionAddressType.differentAddress ?
    //                new AddressOptions()
    //                {
    //                    zipcode = proc.customer.delivery.address.zip,
    //                    city = proc.customer.delivery.address.city,
    //                    street = proc.customer.delivery.address.street,
    //                    houseNumber = proc.customer.delivery.address.nr,
    //                    houseNumberExtra = string.IsNullOrEmpty(proc.customer.delivery.address.nre) ? null : proc.customer.delivery.address.nre,
    //                    district = string.IsNullOrEmpty(answerAddress.Mref) ? Defaults.NA : answerAddress.Mref
    //                }
    //                : new AddressOptions()
    //                {
    //                    zipcode = proc.customer.address.zip,
    //                    city = proc.customer.address.city,
    //                    street = proc.customer.address.street,
    //                    houseNumber = proc.customer.address.nr,
    //                    houseNumberExtra = string.IsNullOrEmpty(proc.customer.address.nre) ? null : proc.customer.address.nre,
    //                    district = string.IsNullOrEmpty(answerAddress.Mref) ? Defaults.NA : answerAddress.Mref
    //                },
    //        };

    //        return m;
    //    }
    //    */
    //    }
    //}
}
