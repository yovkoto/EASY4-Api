namespace Light.Easy.Dsl.Domain.Xml
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Serialization;

    public class SubOrder
    {
        int subOrderID = 0;

        public int GetSubOrderId()
        {
            return ++subOrderID;
        }

        public int GetCurrentSubOrderId()
        {
            return subOrderID;
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "requests")]
    // [ApiXmlNamespace(namespaces = "xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\";xsi:noNamespaceSchemaLocation=\"ENG_ASYNC_FIXEDNET_REQ_2022_002.xsd\"")]
    public class ActivationRequest // : ILogCompatible
    {
        [XmlElement("fixedNetOrder")]
        public Activation Activation { get; set; }

        public string GetContractRequestId()
        {
            return this.Activation.orderId;
        }

        // public static ActivationRequest FromActivation(
        //    ActivationProcess process,
        //    Data.Models.ActivationOrder act,
        //    Principal user,
        //    Web.Models.Order.Brand brand,
        //    ERequestType type,
        //    ProcessStatus status,
        //    ClientSessionData clientData,
        //    Action<ActivationRequest> apply,
        //    bool buvAddress)
        // {
        //    var so = new SubOrder();

        // ActivationCustomer cd = JsonConvert.DeserializeObject<ActivationCustomer>(process.model);
        //    Validity validity = Validity.Parse(act.Product.Validity);
        //    StreetAndHousenumber voStreet = StreetAndHousenumber.Parse(user.voStreet);

        // if (cd.address.city.Length > 24)
        //    {
        //        if (cd.address.city.Contains(" "))
        //        {
        //            var splitted = cd.address.city.Split(' ').ToArray();
        //            cd.address.city = splitted[0] + " " + splitted[1];
        //        }
        //        else if (cd.address.city.Contains("-"))
        //        {
        //            var splitted = cd.address.city.Split('-').ToArray();
        //            cd.address.city = splitted[0] + " " + splitted[1];
        //        }
        //    }

        // if (cd.address.street.Length > 30)
        //    {
        //        if (cd.address.street.Contains(" "))
        //        {
        //            var splitted = cd.address.street.Split(' ').ToArray();
        //            cd.address.street = splitted[0] + " " + splitted[1];
        //        }
        //        else if (cd.address.street.Contains("-"))
        //        {
        //            var splitted = cd.address.street.Split('-').ToArray();
        //            cd.address.street = splitted[0] + " " + splitted[1];
        //        }
        //    }

        // if (cd.deliveryType == EActionAddressType.differentAddress)
        //    {
        //        if (cd.delivery.address.street.Length > 30)
        //        {
        //            if (cd.delivery.address.street.Contains(" "))
        //            {
        //                var splitted = cd.delivery.address.street.Split(' ').ToArray();
        //                cd.delivery.address.street = splitted[0] + " " + splitted[1];
        //            }
        //            else if (cd.delivery.address.street.Contains("-"))
        //            {
        //                var splitted = cd.delivery.address.street.Split('-').ToArray();
        //                cd.delivery.address.street = splitted[0] + " " + splitted[1];
        //            }
        //        }
        //    }

        // var model = new ActivationRequest()
        //    {
        //        Activation = new Activation()
        //        {
        //            print = new Print()
        //            {
        //                posAddress = new POSAddress()
        //                {
        //                    name1 = clientData.Principal.voName,
        //                    street = clientData.Dealer.address.street,
        //                    postalCode = clientData.Dealer.address.zip,
        //                    city = clientData.Dealer.address.city,
        //                    streetNumber = clientData.Dealer.address.nr,
        //                    // Telefon = new Telefon(clientData.Dealer.tel.cc, clientData.Dealer.tel.ndc, clientData.Dealer.tel.sn)
        //                }
        //            },
        //            orderId = act.UniqueContractId,
        //            voId = user.voId,
        //            backendOrder = new ActivationOrder()
        //            {
        //                SalesOrganizations = new List<SalesOrganization>() {
        //                new SalesOrganization() { type = "A", number = user.fnVoid },
        //                new SalesOrganization() { type = "V", number = user.voId },
        //            },
        //                Customer = new CustomerData()
        //                {
        //                    userPassword = cd.password,
        //                    dataProtection = new DataProtection()
        //                    {
        //                        marketingPhoneIndicator = cd.bew.consulting2, // cd.phonebook == EPhonebookType.no ? false : true,
        //                        marketingUseDataIndicator = cd.bew.consulting1
        //                    },
        //                    // identityCardNumber = Shared.Utils.IdCardValidation.Get(cd.legitimation.id),
        //                    foreignIdentityCardNumber = cd.legitimation.id, // Shared.Utils.IdCardValidation.Get(cd.legitimation.id),
        //                    billingAccount = new BillingAccount()
        //                    {
        //                        invoiceDelivery = new InvoiceDelivery()
        //                        {
        //                            // allways webbill
        //                            itemizedBill = cd.evn.evnType == EEvnType.fullEvn ? "complete" : (cd.evn.evnType == EEvnType.shortEvn ? "shortened" : "no"),
        //                            invoiceDeliveryType = "WEBBILL",
        //                        },
        //                        creditCard = new CreditCard()
        //                        {
        //                            creditCardNumber = cd.payment.ccNumber,
        //                            validUntil = new CreditCardValdiity()
        //                            {
        //                                month = cd.payment.ccMonth,
        //                                year = cd.payment.ccYear
        //                            },
        //                            creditInstitution = cd.payment.ccBank
        //                        },
        //                        methodOfPayment = new PaymentMethod()
        //                        {
        //                            // allways debit
        //                            paymentMethod = "DIRECT_DEBIT",
        //                            bankAccount = new BankAccount()
        //                            {
        //                                IBAN = cd.payment.iban,
        //                                BIC = cd.payment.iban.StartsWith("DE") ? null : cd.payment.bic,
        //                                isDeviatingOwner = false,
        //                                // how it used to be
        //                                // owner = cd.customerTypeEnum == ECustomerType.business? cd.payment.owner.PreventLength(50) : (cd.firstname.ToTitleCase() + " " + cd.surname.ToTitleCase()).PreventLength(50),
        //                                owner = cd.payment.owner.PreventLength(50),
        //                                bankAddress = cd.dslInstallationAddressType == EActionAddressCustomerDSLType.differentAddressFromInstallationAddress ?
        //                                    Address.FromCustomerAddressWithCountry(cd.dslInstallationAddress, Address.Country) : Address.FromCustomerAddressWithCountry(cd.address, Address.Country)
        //                            }
        //                        }
        //                    },
        //                    customerToBe = new CustomerToBe()
        //                    {
        //                        mainPrivateCustomer = cd.customerTypeEnum == ECustomerType.business || cd.customerTypeEnum == ECustomerType.soho ?
        //                        null : new PrivateCustomer()
        //                        {
        //                            individual = new Customer()
        //                            {
        //                                salutation = cd.salutation == ESalutation.mr ? Salutations.Mr : Salutations.Mrs,
        //                                forename = cd.firstname.ToTitleCase(),
        //                                name = cd.surname.ToTitleCase(),
        //                                birthDate = cd.birthday.ToString(Defaults.DefaultDateFormatIso),
        //                            },
        //                            contactMedium = new ContactMedium()
        //                            {
        //                                emailAddress = cd.email,
        //                                contactName = ""
        //                            },
        //                            address = cd.dslInstallationAddressType == EActionAddressCustomerDSLType.differentAddressFromInstallationAddress ?
        //                                    Address.FromCustomerAddress(cd.dslInstallationAddress) : Address.FromCustomerAddress(cd.address)
        //                        },
        //                        businessCustomer = cd.customerTypeEnum == ECustomerType.business ? new BusinessCustomer()
        //                        {
        //                            organization = new OrganizationDSL()
        //                            {
        //                                salutation = Salutations.Firma,
        //                                name = cd.businessAddressExtra.firmName.ToUpper(),
        //                                organizationSuffixName = string.IsNullOrEmpty(cd.businessAddressExtra.firmNameAdditional) ? null : cd.businessAddressExtra.firmNameAdditional.ToUpper(),
        //                                incorporationNumber = cd.businessCustomereRegistrationNumber != null
        //                                                      && !cd.businessCustomereRegistrationNumber.numberType.Contains(RegistrationNumberTypes.KeinEintrag)
        //                                                      ? cd.businessCustomereRegistrationNumber.number : null,
        //                                incorporation = cd.businessCustomereRegistrationNumber.numberType,
        //                                incorporationCityName = cd.businessCustomereRegistrationNumber != null
        //                                                        && !cd.businessCustomereRegistrationNumber.numberType.Contains(RegistrationNumberTypes.KeinEintrag)
        //                                                        ? cd.businessCustomereRegistrationNumber.city : null
        //                            },
        //                            contactMedium = new ContactMedium()
        //                            {
        //                                emailAddress = cd.email,
        //                                contactName = cd.businessAddressExtra.firmName
        //                            },
        //                            address = cd.dslInstallationAddressType == EActionAddressCustomerDSLType.differentAddressFromInstallationAddress ?
        //                                    Address.FromCustomerAddress(cd.dslInstallationAddress) : Address.FromCustomerAddress(cd.address)
        //                        } : null,
        //                        soHoCustomer = cd.customerTypeEnum == ECustomerType.soho ? new SohoCustomer()
        //                        {
        //                            organization = new OrganizationDSLSoHO()
        //                            {
        //                                name = cd.businessAddressExtra.firmName.ToUpper(),
        //                                incorporation = "kein Eintrag",
        //                                contactPerson = new ContactPersonSoHo()
        //                                {
        //                                    individual = new Customer()
        //                                    {
        //                                        salutation = cd.salutation == ESalutation.mr ? Salutations.Mr : Salutations.Mrs,
        //                                        forename = cd.firstname.ToTitleCase(),
        //                                        name = cd.surname.ToTitleCase(),
        //                                        birthDate = cd.birthday.ToString(Defaults.DefaultDateFormatIso),
        //                                    },
        //                                    address = cd.dslInstallationAddressType == EActionAddressCustomerDSLType.differentAddressFromInstallationAddress ?
        //                                        Address.FromCustomerAddress(cd.dslInstallationAddress) : Address.FromCustomerAddress(cd.address)
        //                                }
        //                            },
        //                            contactMedium = new ContactMedium()
        //                            {
        //                                emailAddress = cd.email
        //                            },
        //                            address = Address.FromCustomerAddress(cd.address)
        //                        }
        //                        : null
        //                    }
        //                },
        //                orderItem = new ActivationItem()
        //                {
        //                    desiredDate = act.activationTime == EActivationTime.now ? null
        //                    : (act.activationDate.Date > DateTime.Now.Date.AddWorkingDays(7) ? act.activationDate.Date : DateTime.Now.Date.AddWorkingDays(7)).ToString(Defaults.DefaultDateFormatIso),
        //                    signDate = DateTime.Now.ToString(Defaults.DefaultDateFormatIso),
        //                    subOrderID = so.GetSubOrderId().ToString(),
        //                    productOfferingOccurrenceToBe = new Product()
        //                    {
        //                        // v.g. 02.11.2022 why this is hardcoded like that ---> https://lightds.atlassian.net/browse/EPS-401
        //                        // this will only be for dsl16 in the specific address with regio
        //                        // we have created a  virtual product an exact replica (epm config) same like the normaldsl16
        //                        // the goal is in the pricetype which will  be different between the normal and the virtual one                             
        //                        productOfferingCode = VirtualService.ToVodafoneService(act.productId),
        //                        productOfferingName = act.Product.Name,
        //                        minimumContractDuration = validity.duration,
        //                        installationSite = new InstallationSite()
        //                        {
        //                            // https://lightds.atlassian.net/browse/EPS-461
        //                            address = cd.dslInstallationAddressType == EActionAddressCustomerDSLType.differentAddressFromInstallationAddress ?
        //                                Address.FromCustomerAddress(cd.address) : null,
        //                            appartmentHouse = cd.house.homeType == EHomeType.appartmentHouse ?
        //                                new AppartmentHouse()
        //                                {
        //                                    details = cd.house.details,
        //                                    floor = cd.house.floor,
        //                                    entranceLocation = cd.house.entranceLocation,
        //                                    appartmentLocation = cd.house.appartmentLocation

        // } : null,

        // detachedHouse = cd.house.homeType == EHomeType.detachedHouse ? new House()
        //                            {
        //                                details = cd.house.details
        //                            } : null,
        //                            accessOwner = (act.activationType == EActivationType.portDefault) && (cd.deviantOwner == EActionDeviantOwnerType.knownOwner) ?
        //                                new DeviantOwner()
        //                                {
        //                                    individual = new AccessOwner()
        //                                    {
        //                                        salutation = cd.mnp.accessOwner.person.salutation == ESalutation.mr ? Salutations.Mr : Salutations.Mrs,
        //                                        title = string.IsNullOrEmpty(cd.mnp.accessOwner.person.title) ? null : cd.mnp.accessOwner.person.title,
        //                                        forename = cd.mnp.accessOwner.person.firstname,
        //                                        name = cd.mnp.accessOwner.person.surname,
        //                                        birthDate = cd.birthday.ToString(Defaults.DefaultDateFormatIso)
        //                                    },
        //                                    address = Address.FromCustomerAddress(cd.mnp.accessOwner.address)
        //                                } : null,
        //                            previousAccessOwner = cd.prevOwner == EPreviousAccessOwner.previousOwner ? new AccessOwner()
        //                            {
        //                                salutation = cd.previousAccessOwner.salutation == ESalutation.mr ? Salutations.Mr : Salutations.Mrs,
        //                                forename = cd.previousAccessOwner.firstname,
        //                                name = cd.previousAccessOwner.surname
        //                                // birthDate = cd.previousAccessOwner.birthday.ToString(Defaults.DefaultDateFormatIso)
        //                            } : null,
        //                            previousAccessNumber = cd.prevOwner == EPreviousAccessOwner.previousOwner ? new AccessNumber()
        //                            {
        //                                areaCode = cd.previousAccessNumber.prefix,
        //                                localNumber = cd.previousAccessNumber.number
        //                            } : null,
        //                            moveWithPorting = false
        //                        },
        //                        voice_ProductOfferingOccurrence = new VoiceProductOfferingOccurrence()
        //                        {
        //                            productOfferingCode = "voice",
        //                            productOfferingName = "Festnetz-Flat",
        //                            productPrice = null, // will be set in apply
        //                            fixedNetVoice_ProductBundle = new FixedNetVoiceProductBundle()
        //                            {
        //                                subOrderID = so.GetSubOrderId().ToString(),
        //                                fixedNetVoiceAccess_Product = new FixedNetVoiceAccessProduct()
        //                                {
        //                                    subOrderID = so.GetSubOrderId().ToString(),
        //                                    clir = false,
        //                                    block0900 = cd.fixedNetVoiceAccess_Product == null ? null : (cd.fixedNetVoiceAccess_Product.block0900 == BlockCalls.block0900Yes ? "" : null),
        //                                    blockNonEU = cd.fixedNetVoiceAccess_Product == null ? null : (cd.fixedNetVoiceAccess_Product.blockNonEU == BlockCalls.blockNonEUYes ? "" : null),
        //                                    blockForeignCountry = cd.fixedNetVoiceAccess_Product == null ? null : (cd.fixedNetVoiceAccess_Product.blockForeignCountry == BlockCalls.blockForeignCountryYes ? "" : null)

        // },
        //                                chargingOptions_Product = act.ServicesList.Where(x => !string.IsNullOrEmpty(x)).Count() > 0 ?
        //                                    new ChargingOptionsProduct()
        //                                    {
        //                                        subOrderID = so.GetSubOrderId().ToString(),
        //                                        tariffOptions = new List<ChargingTariffOption>()
        //                                    } : null
        //                            }
        //                        },
        //                        internetFlat_ProductOfferingOccurrence = new InternetFlatProductOfferingOccurrence()
        //                        {
        //                            productOfferingCode = "internetFlat",
        //                            productOfferingName = "Internet-Flat",
        //                            internet_Product = new InternetProduct()
        //                            {
        //                                subOrderID = so.GetSubOrderId().ToString()
        //                            }
        //                        },
        //                        security_ProductOfferingOccurrence = act.ServicesList.IndexOf("security") > -1 ? new SecurityProductOfferingOccurrence()
        //                        {
        //                            productOfferingCode = "",
        //                            productOfferingName = "",
        //                            minimumContractDuration = "0",
        //                            productPrice = new Brand.Models.xml.dsl.ProductPrice()
        //                            {
        //                                name = "",
        //                                type = ""
        //                            },
        //                            securityPackage_Product = new SecurityPackageProduct()
        //                            {
        //                                subOrderID = so.GetSubOrderId().ToString()
        //                            }
        //                        } : null,
        //                        hardware_ProductOfferingOccurrence = new List<HardwareProductOfferingOccurrence>()
        //                        // {
        //                        //    hw_Product = new HardwareProduct() {
        //                        //        subOrderID = so.GetSubOrderId().ToString()
        //                        //    }
        //                        // }
        //                    },
        //                }
        //            }
        //        }
        //    };

        // // add hardware for DSL
        //    model.Activation.backendOrder.orderItem.productOfferingOccurrenceToBe.hardware_ProductOfferingOccurrence.Add(
        //        new HardwareProductOfferingOccurrence()
        //        {
        //            hw_Product = new HardwareProduct()
        //            {
        //                subOrderID = so.GetSubOrderId().ToString()
        //            }
        //        }
        //    );

        // if (buvAddress && (act.ServicesList.IndexOf("auto92") > -1 || act.ServicesList.IndexOf("auto93") > -1))
        //    {
        //        model.Activation.backendOrder.orderItem.productOfferingOccurrenceToBe.hardware_ProductOfferingOccurrence.Add(
        //                       new HardwareProductOfferingOccurrence()
        //                       {
        //                           hw_Product = new HardwareProduct()
        //                           {
        //                               subOrderID = so.GetSubOrderId().ToString()
        //                           }
        //                       }
        //                   );
        //    }

        // // append services as hardware
        //    foreach (var s in act.ServicesList)
        //    {
        //        var hw = brand.subs.Where(x => x.id == s).FirstOrDefault();

        // if (hw != null && !s.Contains("auto"))
        //        { // in order to preserve fees calculation in the basket we will remove auto inclus. promos here
        //            model.Activation.backendOrder.orderItem.productOfferingOccurrenceToBe.hardware_ProductOfferingOccurrence.Add(
        //                new HardwareProductOfferingOccurrence()
        //                {
        //                    hw_Product = new HardwareProduct()
        //                    {
        //                        subOrderID = so.GetSubOrderId().ToString(),
        //                        hwCode = s
        //                    }
        //                }
        //            );
        //        }
        //    }

        // if (cd.customerTypeEnum == ECustomerType.business)
        //    {
        //        ContactMedium.FromTel(model.Activation.backendOrder.Customer.customerToBe.businessCustomer.contactMedium, cd.house.tel);

        // }
        //    else if (cd.customerTypeEnum == ECustomerType.soho)
        //    {
        //        ContactMedium.FromTel(model.Activation.backendOrder.Customer.customerToBe.soHoCustomer.contactMedium, cd.house.tel);
        //    }
        //    else
        //    {
        //        ContactMedium.FromTel(model.Activation.backendOrder.Customer.customerToBe.mainPrivateCustomer.contactMedium, cd.house.tel);
        //    }

        // if (cd.legitimation.type == EIDCardType.german)
        //    {
        //        model.Activation.backendOrder.Customer.billingAccount.creditCard = null;
        //        model.Activation.backendOrder.Customer.foreignIdentityCardNumber = null;
        //        model.Activation.backendOrder.Customer.identityCardNumber = cd.customerTypeEnum == ECustomerType.business ? null :
        //            (new PrivateCustomerHelper()).applyGermanRules(cd.legitimation.id);
        //    }

        // if (cd.deliveryType == EActionAddressType.differentAddress)
        //    {
        //        model.Activation.backendOrder.orderItem.productRecipient = new ProductRecipient()
        //        {
        //            Item = new Individual()
        //            {
        //                forename = cd.delivery.person.firstname,
        //                name = cd.delivery.person.surname,
        //                salutation = cd.delivery.person.salutation == ESalutation.mr ? SalutationIndividualTyp.Herr : SalutationIndividualTyp.Frau,
        //                birthDate = cd.delivery.person.birthday,

        // },
        //            contactMedium = new ContactMedium()
        //            {
        //                contactName = cd.delivery.person.fullName,
        //                emailAddress = cd.email
        //            },
        //            address = Address.FromCustomerAddress(cd.delivery.address)
        //        };

        // ContactMedium.FromTel(model.Activation.backendOrder.orderItem.productRecipient.contactMedium, cd.house.tel);
        //    }

        // apply?.Invoke(model);

        // return model;
        // }
    }

    [Serializable]
    [XmlRoot(ElementName = "requests")]
    // [ApiXmlNamespace(namespaces = "xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\";xsi:noNamespaceSchemaLocation=\"ENG_ASYNC_FIXEDNET_CHANGE_REQ_2022_002.xsd\"")]
    public class ExistingActivationRequest // : ILogCompatible
    {
        [XmlElement("fixedNetOrderChange")]
        public ExistingActivation ExistingActivation { get; set; }

        public string GetContractRequestId()
        {
            return this.ExistingActivation.orderId;
        }

        /*
         public static ExistingActivationRequest FromExistingActivation(
            ActivationProcess process,
            Data.Models.ActivationOrder act,
            Principal user,
            Web.Models.Order.Brand brand,
            ERequestType type,
            ProcessStatus status,
            ClientSessionData clientData,
            Action<ExistingActivationRequest> apply)
        {
            // take all info from parent(subhandy)

            var so = new SubOrder();

            ActivationCustomer cd = JsonConvert.DeserializeObject<ActivationCustomer>(process.model);
            Validity validity = Validity.Parse(act.Product.Validity);
            StreetAndHousenumber voStreet = StreetAndHousenumber.Parse(user.voStreet);

            VoiceProductOfferingOccurrence voice_ProductOfferingOccurrence = JsonConvert.DeserializeObject<VoiceProductOfferingOccurrence>(cd.contracts[0].bookedProduct.voice_ProductOfferingOccurrence);
            SecurityProductOfferingOccurrence securityProductOfferingOccurrence = null;
            InternetFlatProductOfferingOccurrence internetFlat_ProductOfferingOccurrence = JsonConvert.DeserializeObject<InternetFlatProductOfferingOccurrence>(cd.contracts[0].bookedProduct.internetFlat_ProductOfferingOccurrence);
            List<HardwareProductOfferingOccurrence> hardware_ProductOfferingOccurrence = JsonConvert.DeserializeObject<List<HardwareProductOfferingOccurrence>>(cd.contracts[0].bookedProduct.hardware_ProductOfferingOccurrence);

            if (!String.IsNullOrEmpty(cd.contracts[0].bookedProduct.security_ProductOfferingOccurrence))
            {
                securityProductOfferingOccurrence = new SecurityProductOfferingOccurrence();
                securityProductOfferingOccurrence = JsonConvert.DeserializeObject<SecurityProductOfferingOccurrence>(cd.contracts[0].bookedProduct.security_ProductOfferingOccurrence);
            }

            var splittedLoginNumber = cd.loginModel.ecusername.Split('-');

            var model = new ExistingActivationRequest()
            {
                ExistingActivation = new ExistingActivation()
                {
                    print = new Print()
                    {
                        posAddress = new POSAddress()
                        {
                            name1 = clientData.Principal.voName,
                            street = clientData.Dealer.address.street,
                            postalCode = clientData.Dealer.address.zip,
                            city = clientData.Dealer.address.city,
                            streetNumber = clientData.Dealer.address.nr,

                        }
                    },
                    orderId = act.UniqueContractId,
                    voId = user.voId,
                    backendOrder = new ExistingActivationOrder()
                    {
                        SalesOrganizations = new List<SalesOrganization>() {
                            new SalesOrganization() { type = "A", number = user.fnVoid },
                            new SalesOrganization() { type = "V", number = user.voId }
                        },
                        Customer = new CustomerExistingData()
                        {
                            userPassword = cd.password,
                            dataProtection = new DataProtectionEmpty(),
                            billingAccount = new BillingExistingAccount()
                            {
                                invoiceDelivery = new InvoiceDelivery()
                                {
                                    // allways webbill
                                    itemizedBill = "no",
                                    invoiceDeliveryType = "WEBBILL",
                                }
                            },
                            customerAsIs = new CustomerAsIs()
                            {
                                mainPrivateCustomer = new PrivateCustomer()
                                {
                                    individual = new Customer()
                                    {
                                        salutation = cd.salutation == ESalutation.mr ? Salutations.Mr : Salutations.Mrs,
                                        forename = cd.firstname.ToTitleCase(),
                                        name = cd.surname.ToTitleCase(),
                                        birthDate = cd.birthday.ToString(Defaults.DefaultDateFormatIso),
                                    },
                                    contactMedium = new ContactMedium()
                                    {
                                        contactName = cd.firstname + " " + cd.surname,
                                        mobilePhoneNumber = null,
                                        fixedNetPhoneNumber = cd.contracts[0].contactMediumFestnetzNumber != null ? new FixedNetPhoneNumber()
                                        {
                                            areaCode = cd.contracts[0].contactMediumFestnetzNumber.areaCode,
                                            localNumber = cd.contracts[0].contactMediumFestnetzNumber.localNumber
                                        } : null,
                                        emailAddress = cd.email,

                                        serialNumber = cd.roleId
                                    },
                                    address = new Address()
                                    {
                                        street = cd.address.street,
                                        streetNumber = cd.address.nr + (cd.address.nre != null ? cd.address.nre : ""),
                                        postalCode = cd.address.zip,
                                        city = cd.address.city
                                    }
                                }
                            },
                            customerToBe = new CustomerToBe()
                            {
                                mainPrivateCustomer = new PrivateCustomer()
                                {
                                    individual = new Customer()
                                    {
                                        salutation = cd.salutation == ESalutation.mr ? Salutations.Mr : Salutations.Mrs,
                                        forename = cd.firstname.ToTitleCase(),
                                        name = cd.surname.ToTitleCase(),
                                        birthDate = cd.birthday.ToString(Defaults.DefaultDateFormatIso),
                                    },
                                    contactMedium = new ContactMedium()
                                    {
                                        contactName = cd.firstname + " " + cd.surname,
                                        mobilePhoneNumber = null,
                                        fixedNetPhoneNumber = cd.contracts[0].contactMediumFestnetzNumber != null ? new FixedNetPhoneNumber()
                                        {
                                            areaCode = cd.contracts[0].contactMediumFestnetzNumber.areaCode,
                                            localNumber = cd.contracts[0].contactMediumFestnetzNumber.localNumber
                                        } : null,
                                        emailAddress = cd.email,
                                        serialNumber = cd.roleId
                                    },
                                    address = new Address()
                                    {
                                        street = cd.address.street,
                                        streetNumber = cd.address.nr + (cd.address.nre != null ? cd.address.nre : ""),
                                        postalCode = cd.address.zip,
                                        city = cd.address.city
                                    }
                                }
                            }
                        },
                        customerInformationStatus = new CustomerInformationStatus()
                        {
                            billingAccountStatus = new BillingAccountStatus()
                            {
                                accountNumber = cd.contracts[0].status.billingAccountStatus.accountNumber,
                                dueDate = cd.contracts[0].status.billingAccountStatus.dueDate
                            },
                            customerType = new CustomerType()
                            {
                                category = cd.contracts[0].status.customerType.category,
                                serviceProvider = cd.contracts[0].status.customerType.serviceProvider
                            }
                        },
                        CustomerNumber = cd.contracts[0].customerId,
                        orderItem = new ExistingActivationItem()
                        {
                            signDate = DateTime.Now.ToString(Defaults.DefaultDateFormatIso),
                            productOfferingOccurrenceAsIs = new ExistingProduct()
                            {
                                serialNumber = cd.contracts[0].bookedProduct.serialNumber,
                                productOfferingCode = cd.contracts[0].bookedProduct.id,
                                productOfferingName = cd.contracts[0].bookedProduct.name,
                                minimumContractDuration = cd.contracts[0].bookedProduct.minimumContractDuration,
                                voice_ProductOfferingOccurrence = new VoiceProductOfferingOccurrence()
                                {
                                    productOfferingCode = voice_ProductOfferingOccurrence.productOfferingCode,
                                    productOfferingName = voice_ProductOfferingOccurrence.productOfferingName,
                                    productPrice = new ProductPrice()
                                    {
                                        name = voice_ProductOfferingOccurrence.productPrice.name,
                                        type = voice_ProductOfferingOccurrence.productPrice.type
                                    },
                                    fixedNetVoice_ProductBundle = new FixedNetVoiceProductBundle()
                                    {
                                        subOrderID = so.GetSubOrderId().ToString(),
                                        fixedNetVoiceAccess_Product = new FixedNetVoiceAccessProduct()
                                        {
                                            serialNumber = voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product.serialNumber,
                                            subOrderID = so.GetSubOrderId().ToString(),
                                            connectionType = voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product.connectionType,
                                            multimediaPort = voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product.multimediaPort,
                                            clir = null,
                                            accessNumber = voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product.accessNumber // do this below new list
                                        }
                                    }
                                },
                                internetFlat_ProductOfferingOccurrence = new InternetFlatProductOfferingOccurrence()
                                {
                                    productOfferingCode = internetFlat_ProductOfferingOccurrence.productOfferingCode,
                                    productOfferingName = internetFlat_ProductOfferingOccurrence.productOfferingName,
                                    productPrice = new ProductPrice()
                                    {
                                        name = internetFlat_ProductOfferingOccurrence.productPrice.name,
                                        type = internetFlat_ProductOfferingOccurrence.productPrice.type,
                                    },
                                    internet_Product = new InternetProduct()
                                    {
                                        serialNumber = internetFlat_ProductOfferingOccurrence.internet_Product.serialNumber,
                                        subOrderID = so.GetSubOrderId().ToString(),
                                        bandwidth = internetFlat_ProductOfferingOccurrence.internet_Product.bandwidth,
                                        accessTechnology = cd.contracts[0].bookedProduct.lineType
                                    }
                                },
                                security_ProductOfferingOccurrence = securityProductOfferingOccurrence == null ? null : new SecurityProductOfferingOccurrence()
                                {
                                    productOfferingCode = securityProductOfferingOccurrence.productOfferingCode,
                                    productOfferingName = securityProductOfferingOccurrence.productOfferingName,
                                    minimumContractDuration = securityProductOfferingOccurrence.minimumContractDuration,
                                    productPrice = new ProductPrice()
                                    {
                                        name = securityProductOfferingOccurrence.productPrice.name,
                                        type = securityProductOfferingOccurrence.productPrice.type
                                    },
                                    securityPackage_Product = new SecurityPackageProduct()
                                    {
                                        subOrderID = so.GetSubOrderId().ToString()
                                    }
                                },
                                hardware_ProductOfferingOccurrence = AppendHardware(hardware_ProductOfferingOccurrence, so, process.type, act, brand, true),
                                masteredInAO = cd.contracts[0].bookedProduct.masteredInAO != null ? cd.contracts[0].bookedProduct.masteredInAO : false
                            },
                            productOfferingOccurrenceToBe = new ExistingProduct()
                            {
                                serialNumber = cd.contracts[0].bookedProduct.serialNumber,
                                productOfferingCode = process.type == EBusinessCase.tw ? act.productId : cd.contracts[0].bookedProduct.id,
                                productOfferingName = process.type == EBusinessCase.tw ? act.Product.Name : cd.contracts[0].bookedProduct.name,
                                minimumContractDuration = process.type == EBusinessCase.tw ? validity.duration : cd.contracts[0].bookedProduct.minimumContractDuration,
                                voice_ProductOfferingOccurrence = new VoiceProductOfferingOccurrence()
                                {
                                    productOfferingCode = process.type == EBusinessCase.tw ? "voice" : voice_ProductOfferingOccurrence.productOfferingCode,
                                    productOfferingName = process.type == EBusinessCase.tw ? "Festnetz-Flat" : voice_ProductOfferingOccurrence.productOfferingName,
                                    productPrice = process.type == EBusinessCase.tw ? null : new ProductPrice()
                                    {
                                        name = voice_ProductOfferingOccurrence.productPrice.name,
                                        type = voice_ProductOfferingOccurrence.productPrice.type
                                    },
                                    fixedNetVoice_ProductBundle = new FixedNetVoiceProductBundle()
                                    {
                                        subOrderID = so.GetSubOrderId().ToString(),
                                        fixedNetVoiceAccess_Product = new FixedNetVoiceAccessProduct()
                                        {
                                            serialNumber = voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product.serialNumber,
                                            subOrderID = so.GetSubOrderId().ToString(),
                                            connectionType = process.type == EBusinessCase.tw ? null : voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product.connectionType,
                                            multimediaPort = process.type == EBusinessCase.tw ? null : voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product.multimediaPort,
                                            clir = null,
                                            accessNumber = voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product.accessNumber // do this below new list
                                        },
                                        chargingOptions_Product = process.type == EBusinessCase.tw && act.ServicesList.Count == 0 ? null : new ChargingOptionsProduct() // this where the  bookservice magic happens , add the 2 services bellow      
                                        {
                                            subOrderID = so.GetSubOrderId().ToString(),
                                            tariffOptions = new List<ChargingTariffOption>()  // ADD THE SERVICES MANUALLY BELLOW!!!!!!                                                                      
                                        }
                                    },
                                },
                                internetFlat_ProductOfferingOccurrence = new InternetFlatProductOfferingOccurrence()
                                {
                                    productOfferingCode = process.type == EBusinessCase.tw ? "internetFlat" : internetFlat_ProductOfferingOccurrence.productOfferingCode,
                                    productOfferingName = process.type == EBusinessCase.tw ? "Internet-Flat" : internetFlat_ProductOfferingOccurrence.productOfferingName,
                                    productPrice = process.type == EBusinessCase.tw ? null : new ProductPrice()
                                    {
                                        name = internetFlat_ProductOfferingOccurrence.productPrice.name,
                                        type = internetFlat_ProductOfferingOccurrence.productPrice.type,
                                    },
                                    internet_Product = new InternetProduct()
                                    {
                                        serialNumber = internetFlat_ProductOfferingOccurrence.internet_Product.serialNumber,
                                        subOrderID = so.GetSubOrderId().ToString(),
                                        bandwidth = process.type == EBusinessCase.tw ? null : internetFlat_ProductOfferingOccurrence.internet_Product.bandwidth,
                                        accessTechnology = process.type == EBusinessCase.tw ? null : cd.contracts[0].bookedProduct.lineType
                                    }
                                },
                                hardware_ProductOfferingOccurrence = AppendHardware(hardware_ProductOfferingOccurrence, so, process.type, act, brand, false),
                                masteredInAO = cd.contracts[0].bookedProduct.masteredInAO != null ? cd.contracts[0].bookedProduct.masteredInAO : false
                            }
                        }
                    }
                }
            };

            if (process.type != EBusinessCase.tw)
            {
                var splittedVirtual = act.ServicesList[1].Split('!');

                // v.g. in the future if we will be able to add multiple services at a time - fix
                ChargingTariffOption tarifGK = new ChargingTariffOption() { code = act.ServicesList[0], minDuration = 0 };
                ChargingTariffOption tarifFlat = new ChargingTariffOption() { code = splittedVirtual[0], minDuration = 6 };

                model.ExistingActivation.backendOrder.orderItem.productOfferingOccurrenceToBe.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.chargingOptions_Product.tariffOptions.Add(tarifGK);
                model.ExistingActivation.backendOrder.orderItem.productOfferingOccurrenceToBe.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.chargingOptions_Product.tariffOptions.Add(tarifFlat);
            }

            if (process.type == EBusinessCase.tw)
            {
                apply?.Invoke(model);
            }

            return model;

        }

        public static List<HardwareProductOfferingOccurrence> AppendHardware(List<HardwareProductOfferingOccurrence> hardwareProductOfferingOccurrences,
            SubOrder so,
            EBusinessCase bc,
            Data.Models.ActivationOrder act,
            Web.Models.Order.Brand brand, bool existing)
        {
            List<HardwareProductOfferingOccurrence> allHW = new List<HardwareProductOfferingOccurrence>();

            if (bc == EBusinessCase.tw && !existing)
            {
                HardwareProductOfferingOccurrence hardwareProductOfferingOccurrenceNew = new HardwareProductOfferingOccurrence()
                {
                    hw_Product = new HardwareProduct()
                    {
                        serialNumber = "1111111111111119",
                        subOrderID = so.GetSubOrderId().ToString(),
                        hwCode = act.sub
                    }
                };
                allHW.Add(hardwareProductOfferingOccurrenceNew);

                foreach (var s in act.ServicesList)
                {
                    var hw = brand.subs.Where(x => x.id == s).FirstOrDefault();

                    if (hw != null && !s.Contains("auto"))
                    { // in order to preserve fees calculation in the basket we will remove auto inclus. promos here
                        allHW.Add(
                            new HardwareProductOfferingOccurrence()
                            {
                                hw_Product = new HardwareProduct()
                                {
                                    subOrderID = so.GetSubOrderId().ToString(),
                                    hwCode = s
                                }
                            }
                        );
                    }
                }
            }

            hardwareProductOfferingOccurrences.ForEach(x =>
            {
                HardwareProductOfferingOccurrence hardwareProductOfferingOccurrenceNew = new HardwareProductOfferingOccurrence()
                {
                    hw_Product = new HardwareProduct()
                    {
                        serialNumber = x.hw_Product.serialNumber,
                        subOrderID = so.GetSubOrderId().ToString(),
                        hwCode = x.hw_Product.hwCode,
                        name = x.hw_Product.name,
                        type = x.hw_Product.type,
                        subventionIndicator = x.hw_Product.subventionIndicator,
                        serviceCode = x.hw_Product.serviceCode,
                        rented = x.hw_Product.rented,
                        orderReason = null
                    }
                };
                allHW.Add(hardwareProductOfferingOccurrenceNew);
            });
            return allHW;
        }
         */
    }

    [Serializable]
    [XmlRoot(ElementName = "requests")]
    // [ApiXmlNamespace(namespaces = "xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\";xsi:noNamespaceSchemaLocation=\"ENG_ASYNC_FIXEDNET_REQ_2022_002\"")]
    public class ActivationRequestDo // : ILogCompatible
    {
        public ActivationRequestDoInner fixedNetOrder { get; set; }

        // public static ActivationRequestDo FromActivation(
        //    ActivationProcess process,
        //    Data.Models.ActivationOrder act,
        //    Principal user,
        //    Web.Models.Order.Brand brand,
        //    ERequestType type,
        //    ProcessStatus status,
        //    Action<ActivationRequestDo> apply)
        // {
        //    var step = status.steps.Where(x => x.type == ERequestType.print).First();

        // var print = (step.request as Light.Trustlight.Data.Models.ActivationRequest).request.Replace(".xml", "");

        // ActivationRequestDo model = new ActivationRequestDo()
        //    {
        //        fixedNetOrder = new ActivationRequestDoInner()
        //        {
        //            orderId = act.UniqueContractId,
        //            voId = user.voId,
        //            referenceToPrintOrderId = print
        //        }
        //    };

        // return model;
        // }

        public string GetContractRequestId()
        {
            return this.fixedNetOrder.orderId;
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "requests")]
    // [ApiXmlNamespace(namespaces = "xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\";xsi:noNamespaceSchemaLocation=\"ENG_ASYNC_FIXEDNET_CHANGE_REQ_2022_002.xsd\"")]
    public class ExistingActivationRequestDo // : ILogCompatible
    {
        public ActivationRequestDoInner fixedNetOrderChange { get; set; }

        // public static ExistingActivationRequestDo FromActivation(
        //    ActivationProcess process,
        //    Data.Models.ActivationOrder act,
        //    Principal user,
        //    Web.Models.Order.Brand brand,
        //    ERequestType type,
        //    ProcessStatus status,
        //    Action<ExistingActivationRequestDo> apply)
        // {
        //    var step = status.steps.Where(x => x.type == ERequestType.print).First();

        // var print = (step.request as Light.Trustlight.Data.Models.ActivationRequest).request.Replace(".xml", "");

        // ExistingActivationRequestDo model = new ExistingActivationRequestDo()
        //    {
        //        fixedNetOrderChange = new ActivationRequestDoInner()
        //        {
        //            orderId = act.UniqueContractId,
        //            voId = user.voId,
        //            referenceToPrintOrderId = print
        //        }
        //    };

        // return model;
        // }

        public string GetContractRequestId()
        {
            return this.fixedNetOrderChange.orderId;
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "requests")]
    // [ApiXmlNamespace(namespaces = "xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\";xsi:noNamespaceSchemaLocation=\"ENG_ASYNC_FN_ORDER_STATUS_HISTORY_REQ_2011_001.xsd\"")]
    public class ActivationHistoryStatusRequest
    {
        [XmlElement("fixedNetOrderStatusHistory")]
        public OrderHistoryReq OrderHistory { get; set; }
    }

    [Serializable]
    public class OrderHistoryReq
    {
        [XmlElement("orderId")]
        public string orderId { get; set; }

        [XmlElement("voId")]
        public string voId { get; set; }

        [XmlElement("searchMode")]
        public SearchMode searchMode { get; set; }
    }

    [Serializable]
    public class SearchMode
    {
        [XmlElement("barcode")]
        public string barcode { get; set; }

        [XmlElement("firstname")]
        public string firstname { get; set; }

        [XmlElement("lastname")]
        public string lastname { get; set; }
    }

    [Serializable]
    public class ActivationRequestDoInner
    {
        public string orderId { get; set; }

        public string voId { get; set; }

        public string referenceToPrintOrderId { get; set; }
    }
}
