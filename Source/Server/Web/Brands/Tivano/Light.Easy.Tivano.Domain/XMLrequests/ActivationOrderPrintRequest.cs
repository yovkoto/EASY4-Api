namespace Light.Easy.Tivano.Domain.XMLrequests
{
    using Easy.Domain.Data;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Serialization;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic;
    using static Light.Easy.Domain.Common.Constants;
    using Light.Easy.Domain.Data.DTO;

    [Serializable]
    [XmlRoot(ElementName = "order")]
    public class ActivationOrderPrintRequestXML
    {
        [XmlElement("accept-email-contract-info")]
        public string AcceptEmailContactInfo { get; set; }

        [XmlElement("credit-check-accepted")]
        public string CreditCheckAccepted { get; set; }

        [XmlElement("order-vo")]
        public string OrderVoid { get; set; }

        [XmlElement("order-void-red", IsNullable = false)]
        public string OrderVoidRed { get; set; }

        [XmlElement("product")]
        public Product Product { get; set; }

        [XmlElement("customer")]
        public Customer Customer { get; set; }

        [XmlElement("installation")]
        public Installation Installation { get; set; }

        [XmlElement("hardware-delivery")]
        public DeliveryGroup DeliveryGroup { get; set; }

        [XmlElement("billing")]
        public Billing Billing { get; set; }

        [XmlElement("marketing")]
        public Marketing Marketing { get; set; }

        [XmlElement("agb-accepted")]
        public string AgbAccepted { get; set; }

        [XmlElement("system-input-channel")]
        public string RequestOrigin { get; set; } = "EASY";

        public static ActivationOrderPrintRequestXML MapOrderToXML(ProcessDTO process, EasyPrincipal easyPrincipal, BrandDTO tivanoCache)
        {
            ActivationOrderPrintRequestXML activationOrderPrintRequest = new ActivationOrderPrintRequestXML();
            var order = process.Orders.First(x => x.BrandId == BrandKeys.Tivano);
            List<string> phoneNums = new List<string> { order.InstallationSite.Tel.Number };

            // activationOrderPrintRequest.AcceptEmailContactInfo = "yes";
            // activationOrderPrintRequest.CreditCheckAccepted = "yes"; //hardcoded
            // activationOrderPrintRequest.AgbAccepted = "yes"; hardcoded
            // activationOrderPrintRequest.Customer.Nationality = "Deutschland";
            activationOrderPrintRequest.OrderVoid = easyPrincipal.FnVoid;
            activationOrderPrintRequest.OrderVoidRed = easyPrincipal.ConfigRules.HasFlag(EConfigRules.UseTivanoFnVoid) ? easyPrincipal.VoId : null;
            activationOrderPrintRequest.Marketing = new Marketing();
            activationOrderPrintRequest.Marketing.AllowDataUsage = process.Customer.Consent.Advertising ? "yes" : "no";
            activationOrderPrintRequest.Marketing.AllowContactPhone = process.Customer.Consent.ShareData ? "yes" : "no";
            activationOrderPrintRequest.Marketing.AllowContactMail = process.Customer.Consent.ShareData ? "yes" : "no";
            PrepareBookedProducts(activationOrderPrintRequest, process, tivanoCache);
            activationOrderPrintRequest.Product.StandartPhonebookData = new StandartPhonebookData() { AllowInverseSearch = "no" };
            activationOrderPrintRequest.Customer = new Customer();
            activationOrderPrintRequest.Customer.CustomerType = "private";
            activationOrderPrintRequest.Customer.FirstName = process.Customer.Firstname;
            activationOrderPrintRequest.Customer.LastName = process.Customer.Surname;
            activationOrderPrintRequest.Customer.Salutation = process.Customer.Salutation == ESalutation.male ? Defaults.Male : Defaults.Female;
            activationOrderPrintRequest.Customer.Email = process.Customer.Email;
            activationOrderPrintRequest.Customer.ContactPhone = new ContactPhone { AreaCode = "0" + order.InstallationSite.Tel.Prefix, Number = phoneNums };
            activationOrderPrintRequest.Customer.Birthday = process.Customer.Birthday?.ToString(Defaults.DefaultDateFormatIso);
            activationOrderPrintRequest.Customer.Keyword = process.Customer.Password;
            activationOrderPrintRequest.Installation = new Installation();

            if (order.InstallationSite.HomeId != string.Empty)
            {
                activationOrderPrintRequest.Installation.HomeId = order.InstallationSite.HomeId;
            }

            if (order.InstallationSite.OwnershipStatus != string.Empty && order.InstallationSite.OwnershipStatus != "Keine")
            {
                activationOrderPrintRequest.Installation.OwnershipStatus = order.InstallationSite.OwnershipStatus;
            }

            if (order.DeliverySite != null && order.DeliverySite.Address != null && !String.IsNullOrEmpty(order.DeliverySite.Address.Street))
            {
                activationOrderPrintRequest.DeliveryGroup = new DeliveryGroup();
                activationOrderPrintRequest.DeliveryGroup.Type = "SPECIFIED_ADDRESS";
                activationOrderPrintRequest.DeliveryGroup.Salutation = order.DeliverySite.Person.Salutation == ESalutation.male ? Defaults.Male : Defaults.Female;
                activationOrderPrintRequest.DeliveryGroup.Firstname = order.DeliverySite.Person.Firstname;
                activationOrderPrintRequest.DeliveryGroup.LastName = order.DeliverySite.Person.Surname;
                activationOrderPrintRequest.DeliveryGroup.Address = new Address();
                activationOrderPrintRequest.DeliveryGroup.Address.Zip = order.DeliverySite.Address.Zip;
                activationOrderPrintRequest.DeliveryGroup.Address.Street = order.DeliverySite.Address.Street;
                activationOrderPrintRequest.DeliveryGroup.Address.City = order.DeliverySite.Address.City;
                activationOrderPrintRequest.DeliveryGroup.Address.StrNr = order.DeliverySite.Address.Nr + (string.IsNullOrEmpty(order.DeliverySite.Address.Nre) ? string.Empty : order.DeliverySite.Address.Nre);
            }

            activationOrderPrintRequest.Installation.Address = new Address()
            {
                Zip = process.Customer.Address.Zip,
                City = process.Customer.Address.City.ReplaceUmlauts(),
                Street = process.Customer.Address.Street.ReplaceUmlauts(),
                StrNr = process.Customer.Address.Nr + process.Customer.Address.Nre
            };

            if (!order.ExcludeXmlProps.HasValue ||
                ((order.ExcludeXmlProps.Value & EExcludeXmlProps.DesiredInstallationDate) != EExcludeXmlProps.DesiredInstallationDate))
            {
                activationOrderPrintRequest.Installation.DesiredInstDate = (order.ActivationDate.Date == DateTime.Today) ? AddBusinessDays(order.ActivationDate, 21).ToString("yyyy-MM-dd") : order.ActivationDate.ToString("yyyy-MM-dd");
            }

            // then the customer selected different installation address in the ui
            if (order.InstallationSite != null && !string.IsNullOrEmpty(order.InstallationSite.Street))
            {
                activationOrderPrintRequest.Customer.Address = new Address()
                {
                    Zip = order.InstallationSite.Zip,
                    City = order.InstallationSite.City.ReplaceUmlauts(),
                    Street = order.InstallationSite.Street.ReplaceUmlauts(),
                    StrNr = order.InstallationSite.Nr + order.InstallationSite.Nre
                };
            }

            activationOrderPrintRequest.Installation.LocationDetails = new LocationDetails()
            {
                BuildingType = order.InstallationSite.HomeType == (int)EHomeType.AppartmentHouse ? EHomeTypeDefault.Apartment : EHomeTypeDefault.House
            };

            if (order.InstallationSite.HomeType == (int)EHomeType.AppartmentHouse)
            {
                activationOrderPrintRequest.Installation.LocationDetails.BuildingEntry = order.InstallationSite.EntranceLocation;
                activationOrderPrintRequest.Installation.LocationDetails.BuildingFloor = order.InstallationSite.Floor;
                activationOrderPrintRequest.Installation.LocationDetails.BuildingFlat = order.InstallationSite.ApartmentLocation.ToLower();

                if (order.InstallationSite.Details != string.Empty)
                {
                    activationOrderPrintRequest.Installation.LocationDetails.TaeLocation = order.InstallationSite.Details;
                }
            }

            activationOrderPrintRequest.Billing = new Billing();
            activationOrderPrintRequest.Billing.BillingType = process.Customer.Evn.BillingType == EBillingType.online ? EBillingType.online.ToString() : EBillingType.email.ToString();
            activationOrderPrintRequest.Billing.PaymentType = "direct-debit";
            activationOrderPrintRequest.Billing.AccountingDetail = process.Customer.Evn.EvnType == EEvnType.shortEvn ? "short" : (process.Customer.Evn.EvnType == EEvnType.fullEvn ? "full" : "none"); // only 1 option in the ui actually
            activationOrderPrintRequest.Billing.Iban = process.Customer.Payment.Iban;
            activationOrderPrintRequest.AgbAccepted = "yes";

            if (order.ActivationType != EActivationType.portDefault)
            {
                return activationOrderPrintRequest;
            }

            activationOrderPrintRequest.Installation.Provider = order.Config[0].Provider;
            List<string> numbers = new List<string>();
            if (order.Config[0].Msisdn.Contains(";"))
            {
                string[] pairs = order.Config[0].Msisdn.Split(';');
                numbers.AddRange(from pair in pairs select pair.Split('-') into parts where parts.Length == 2 select parts[1]);
            }
            else
            {
                numbers.Add(order.Config[0].Msisdn.Split("-")[1]);
            }

            activationOrderPrintRequest.Installation.PortingNumber = new ContactPhone
            {
                AreaCode = order.Config[0].Msisdn.Split("-")[0],
                Number = numbers
            };

            return activationOrderPrintRequest;
        }

        public static DateTime AddBusinessDays(DateTime startDate, int days)
        {
            DateTime result = startDate;

            while (days > 0)
            {
                result = result.AddDays(1);
                
                if (result.DayOfWeek != DayOfWeek.Saturday && result.DayOfWeek != DayOfWeek.Sunday)
                {
                    days--;
                }
            }

            return result;
        }

        public static void PrepareBookedProducts(ActivationOrderPrintRequestXML req, ProcessDTO process, BrandDTO tivanoCache)
        {
            var order = process.Orders.Where(x => x.BrandId == BrandKeys.Tivano).FirstOrDefault();

            var productId = process.Orders[0].Selection.Children[0].Id;

            if (order.Selection.Children[0].Id.Contains("!"))
            {
                productId = order.Selection.Children[0].Id.Split('!')[0];
            }

            req.Product = new Product();
            req.Product.Id = productId;
            req.Product.option = new List<Option>
            {
                new Option() { Value = order.Selection.Children[0].Children[0].Id, Id = "Hardware.Modem" }
            };

            order.Selection.Children[0].Children[0].Children.ForEach(x =>
            {
                var epmService = tivanoCache.Options.FirstOrDefault(s => s.Id == x.Id);

                if (epmService != null)
                {
                    // v.g. because regio is type 3 and hard to exclude find a better way 20240226
                    if (epmService.BrandId == 6 && !epmService.Id.StartsWith("RZG"))
                    {
                        var option = new Option
                        {
                            Id = epmService.Name,
                            Value = x.Id.Contains("!") ? x.Id.Split("!")[0] : x.Id
                        };

                        req.Product.option.Add(option);
                    }
                }
            });

            if (process.Current.PortingNumberType != EPortingNumberType.multiple)
            {
                var mandatoryServices = tivanoCache.Maps.Where(m => m.ProductId == order.Selection.Children[0].Id
                                                                              && m.HardwareId == order.Selection.Children[0].Children[0].Id
                                                                              && m.Mandatory
                                                                              && m.ServiceType == EServiceType.inclusiveHidden).ToList();

                var servicesToRemove = tivanoCache.Maps.Where(m => m.ProductId == order.Selection.Children[0].Id
                                                                 && m.HardwareId == order.Selection.Children[0].Children[0].Id
                                                                 && m.Mandatory
                                                                 && m.ConfigType == EConfigTypeProductSubService.TivanoMultiPorting).ToList();

                if (mandatoryServices.Count > 0)
                {
                    mandatoryServices.ForEach(ser =>
                    {
                        var epmServiceMandatory = tivanoCache.Options.FirstOrDefault(s => s.Id == ser.OptionId);

                        if (epmServiceMandatory != null)
                        {
                            req.Product.option.Add(new Option { Value = ser.OptionId, Id = epmServiceMandatory.Name });
                        }
                    });
                }

                foreach (var serviceToRemove in servicesToRemove)
                {
                    var optionToRemove = req.Product.option.FirstOrDefault(opt => opt.Value == serviceToRemove.OptionId);
                    if (optionToRemove != null)
                    {
                        req.Product.option.Remove(optionToRemove);
                    }
                }

                // 2024-11-28 sm: fix mandatory if selected Gigacombi
                // 2025-02-18 sm+sp: raus
                //if (req.Product.option.Select(x => x.Id).Contains("AllInOne.Marker"))
                //{
                //    var goody = tivanoCache.Options.FirstOrDefault(s => s.Id == "AiOTelefonFlatVorteil");

                //    req.Product.option.Add(new Option()
                //    {
                //        Id = goody.Name,
                //        Value = goody.Id
                //    });
                //}
            }

            if (process.Current.PortingNumberType == EPortingNumberType.multiple &&
                process.Current.BrandId == BrandKeys.Tivano &&
                order.ActivationType == EActivationType.portDefault)
            {
                req.Product.option.Add(new Option() { Value = "Rufnummer2+", Id = "Phone.RufnummernPortierung" });
            }
            else if (order.ActivationType == EActivationType.portDefault)
            {
                req.Product.option.Add(new Option() { Value = "Rufnummer1", Id = "Phone.RufnummernPortierung" });
            }
        }
    }

    [Serializable()]
    public class Product
    {

        [XmlElement("id")]
        public string Id { get; set; }

        [XmlElement("option")]
        public List<Option> option { get; set; }

        [XmlElement("standard-phonebook-data")]
        public StandartPhonebookData StandartPhonebookData { get; set; }
    }

    [Serializable()]
    public class Option
    {
        [XmlElement("id")]
        public string Id { get; set; }

        [XmlElement("value")]
        public string Value { get; set; }
    }

    [Serializable]
    public class StandartPhonebookData
    {
        [XmlElement("allow-inverse-search")]
        public string AllowInverseSearch { get; set; }
    }

    [Serializable]
    public class Customer
    {

        [XmlElement("salutation")]
        public string Salutation { get; set; }

        [XmlElement("firstname")]
        public string FirstName { get; set; }

        [XmlElement("lastname")]
        public string LastName { get; set; }

        [XmlElement("birthdate")]
        public string Birthday { get; set; }

        [XmlElement("address")]
        public Address Address { get; set; }

        [XmlElement("email")]
        public string Email { get; set; }

        [XmlElement("contact-phone")]
        public ContactPhone ContactPhone { get; set; }

        [XmlElement("keyword")]
        public string Keyword { get; set; }

        [XmlElement("nationality")]
        public string Nationality { get; set; }

        [XmlElement("customer-type")]
        public string CustomerType { get; set; }
    }

    [Serializable]
    public class ContactPhone
    {
        [XmlElement("areacode")]
        public string AreaCode { get; set; }

        [XmlElement("number")]
        public List<string> Number { get; set; }
    }

    [Serializable]
    public class Installation
    {
        [XmlElement("address")]
        public Address Address { get; set; }

        [XmlElement("location-details")]
        public LocationDetails LocationDetails { get; set; }

        [XmlElement("ownership-status")]
        public string OwnershipStatus { get; set; }

        [XmlElement("home-id")]
        public string HomeId { get; set; }

        [XmlElement("previous-provider")]
        public string Provider { get; set; }

        [XmlElement("existing-phone-numbers", IsNullable = false)]
        public ContactPhone PortingNumber { get; set; }

        [XmlElement("desired-installation-date")]
        public string DesiredInstDate { get; set; }
    }

    [Serializable]
    public class DeliveryGroup
    {
        private const string DefaultGroupValue = "FIXED_NET";

        [XmlAttribute("group")]
        public string Group { get; set; } = DefaultGroupValue;

        [XmlElement("type")]
        public string Type { get; set; }

        [XmlElement("salutation")]
        public string Salutation { get; set; }

        [XmlElement("firstname")]
        public string Firstname { get; set; }

        [XmlElement("lastname")]
        public string LastName { get; set; }

        [XmlElement("address")]
        public Address Address { get; set; }
    }

    [Serializable]
    public class Address
    {
        [XmlElement("zip")]
        public string Zip { get; set; }

        [XmlElement("city")]
        public string City { get; set; }

        [XmlElement("street")]
        public string Street { get; set; }

        [XmlElement("no")]
        public string StrNr { get; set; }
    }

    [Serializable]
    public class LocationDetails
    {
        [XmlElement("building-type")]
        public string BuildingType { get; set; }

        [XmlElement("building-entry")]
        public string BuildingEntry { get; set; }

        [XmlElement("building-floor")]
        public string BuildingFloor { get; set; }

        [XmlElement("building-flat")]
        public string BuildingFlat { get; set; }

        [XmlElement("tae-location")]
        public string TaeLocation { get; set; }
    }

    [Serializable]
    public class Billing
    {
        [XmlElement("billing-type")]
        public string BillingType { get; set; }

        [XmlElement("payment-type")]
        public string PaymentType { get; set; }

        [XmlElement("accounting-detail")]
        public string AccountingDetail { get; set; }

        [XmlElement("iban")]
        public string Iban { get; set; }

        [XmlElement("bic")]
        public string BIC { get; set; }
    }

    [Serializable]
    public class Marketing
    {
        [XmlElement("allow-data-usage")]
        public string AllowDataUsage { get; set; }

        [XmlElement("allow-contact-phone")]
        public string AllowContactPhone { get; set; }

        [XmlElement("allow-contact-mail")]
        public string AllowContactMail { get; set; }
    }
}
