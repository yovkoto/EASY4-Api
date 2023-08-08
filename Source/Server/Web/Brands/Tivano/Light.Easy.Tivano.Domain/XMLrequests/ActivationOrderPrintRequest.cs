namespace Light.Easy.Tivano.Domain.XMLrequests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Serialization;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic;

    [Serializable()]
    [XmlRoot(ElementName = "order")]
    public class ActivationOrderPrintRequestXML
    {
        [XmlElement("accept-email-contract-info")]
        public string AcceptEmailContactInfo { get; set; }

        [XmlElement("credit-check-accepted")]
        public string CreditCheckAccepted { get; set; }

        [XmlElement("order-vo")]
        public string OrderVoid { get; set; }

        [XmlElement("product")]
        public Product Product { get; set; }

        [XmlElement("customer")]
        public Customer Customer { get; set; }

        [XmlElement("installation")]
        public Installation Installation { get; set; }

        [XmlElement("billing")]
        public Billing Billing { get; set; }

        [XmlElement("marketing")]
        public Marketing Marketing { get; set; }

        [XmlElement("agb-accepted")]
        public string AgbAccepted { get; set; }

        public static ActivationOrderPrintRequestXML MapOrderToXML(ProcessDTO process, EasyPrincipal easyPrincipal, ContainerCache cache)
        {
            ActivationOrderPrintRequestXML activationOrderPrintRequest = new ActivationOrderPrintRequestXML();

            //activationOrderPrintRequest.AcceptEmailContactInfo = "yes"; 
            //activationOrderPrintRequest.CreditCheckAccepted = "no"; 
            //activationOrderPrintRequest.AgbAccepted = "yes"; 
            //activationOrderPrintRequest.OrderVoid = "97564551";  
            // activationOrderPrintRequest.Customer.Nationality = "Deutschland"; 
            // activationOrderPrintRequest.Customer.CustomerType = "private"; 
            //activationOrderPrintRequest.Marketing = new Marketing();
            //activationOrderPrintRequest.Marketing.AllowDataUsage = "yes"; 
            //activationOrderPrintRequest.Marketing.AllowContactPhone = "no"; 
            //activationOrderPrintRequest.Marketing.AllowContactMail = "yes"; 

            PrepareBookedProducts(activationOrderPrintRequest, cache, process);

            activationOrderPrintRequest.Product.StandartPhonebookData = new StandartPhonebookData() { AllowInverseSearch = "no" }; //hardcoded

            activationOrderPrintRequest.Customer = new Customer();
            activationOrderPrintRequest.Customer.FirstName = process.Customer.Firstname;
            activationOrderPrintRequest.Customer.LastName = process.Customer.Surname;
            activationOrderPrintRequest.Customer.Salutation = process.Customer.Salutation == Easy.Domain.Common.Enums.ESalutation.male ? Defaults.Male : Defaults.Female;
            activationOrderPrintRequest.Customer.Email = process.Customer.Email;
            activationOrderPrintRequest.Customer.ContactPhone = new ContactPhone();
            activationOrderPrintRequest.Customer.ContactPhone.AreaCode = "0173"; // from house object
            activationOrderPrintRequest.Customer.ContactPhone.Number = "8520029"; // from house object
            activationOrderPrintRequest.Customer.Birthday = process.Customer.Birthday?.ToString(Defaults.DefaultDateFormatIso);
            activationOrderPrintRequest.Customer.Keyword = process.Customer.Password;
            activationOrderPrintRequest.Installation = new Installation();
            activationOrderPrintRequest.Installation.Address = new Address()
            {
                Zip = process.Customer.Address.Zip,
                City = process.Customer.Address.City,
                Street = process.Customer.Address.Street,
                StrNr = process.Customer.Address.Nr
            };
            activationOrderPrintRequest.Installation.LocationDetails = new LocationDetails() { BuildingType = "EFH", BuildingEntry = "VH", BuildingFloor = "K", BuildingFlat = "links", TaeLocation = "vorn oben" };
            activationOrderPrintRequest.Billing = new Billing();
            activationOrderPrintRequest.Billing.BillingType = "online"; // only 1 option radio in ui
            activationOrderPrintRequest.Billing.PaymentType = "direct-debit";
            activationOrderPrintRequest.Billing.AccountingDetail = "short"; // Übersicht Mini only this option in the ui
            activationOrderPrintRequest.Billing.Iban = process.Customer.Payment.Iban;
            //activationOrderPrintRequest.Billing.BIC = process.Customer.Payment. 
            activationOrderPrintRequest.AgbAccepted = "yes"; // hardcoded
         
            return activationOrderPrintRequest;
        }
    
        public static void PrepareBookedProducts(ActivationOrderPrintRequestXML req, ContainerCache cache, ProcessDTO process)
        {
            req.Product = new Product();
            req.Product.Id = process.Orders[0].Selection.Children[0].Id;
            req.Product.option = new List<Option>();
            req.Product.option.Add(new Option() { Value = process.Orders[0].Selection.Children[0].Children[0].Id, Id = "Hardware.Modem" });
            process.Orders[0].Selection.Children[0].Children[0].Children.ForEach(x =>
            {
                var epmService = cache.Options.Where(s => s.Id == x.Id).FirstOrDefault();
                if (epmService != null)
                {
                    req.Product.option.Add(new Option() { Value = x.Id, Id = epmService.Name });
                }
            });

            var mandatoryServices = cache.OptionMaps.Where(m => m.ProductKey == req.Product.Id
                                                                && m.HardwareKey == process.Orders[0].Selection.Children[0].Children[0].Id
                                                                && m.Mandatory != null
                                                                && m.Mandatory == true && m.ServiceType == EServiceType.inclusiveHidden).ToList();



            if (mandatoryServices != null && mandatoryServices.Count > 0)
            {
                mandatoryServices.ForEach(ser =>
                {
                    var epmServiceMandatory = cache.Options.Where(s => s.Id == ser.OptionKey).FirstOrDefault();

                    if (epmServiceMandatory != null)
                    {
                        req.Product.option.Add(new Option() { Value = ser.OptionKey, Id = epmServiceMandatory.Name });
                    }
                });
            }

            //activationOrderPrintRequest.Product.option.Add(new Option() { Value = "FritzBox7590AXPromo", Id = "Hardware.Modem" });
            //activationOrderPrintRequest.Product.option.Add(new Option() { Value = "SecureNet", Id = "Internet.Security" });
            //activationOrderPrintRequest.Product.option.Add(new Option() { Value = "MobileEuroFlat", Id = "Phone.Extra" });


            //activationOrderPrintRequest.Product.option.Add(new Option() { Value = "24", Id = "Mindestvertragslaufzeit" });
            //activationOrderPrintRequest.Product.option.Add(new Option() { Value = "Standardanschluss", Id = "Phone.Anschluss" });
            //activationOrderPrintRequest.Product.option.Add(new Option() { Value = "Online", Id = "Rechnungsversand" });
            //activationOrderPrintRequest.Product.option.Add(new Option() { Value = "Bankeinzug", Id = "Zahlungsart" });
            //activationOrderPrintRequest.Product.option.Add(new Option() { Value = "BE-FIB", Id = "Bereitstellung" });
            //activationOrderPrintRequest.Product.option.Add(new Option() { Value = "Installationspaket-FIB-01", Id = "Installationspaket" });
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
        public string Number { get; set; }
    }

    [Serializable]
    public class Installation
    {
        [XmlElement("address")]
        public Address Address { get; set; }

        [XmlElement("location-details")]
        public LocationDetails LocationDetails { get; set; }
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

        [XmlElement("Building-floor")]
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
