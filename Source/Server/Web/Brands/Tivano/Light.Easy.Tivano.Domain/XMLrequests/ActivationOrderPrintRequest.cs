namespace Light.Easy.Tivano.Domain.XMLrequests
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml.Serialization;

    [Serializable()]
    [XmlRoot(ElementName = "order")]
    public class ActivationOrderPrintRequestXML
    {
        [XmlElement("accept-email-contract-info")]
        public string AcceptEmailContactInfo { get; set; }

        [XmlElement("credit-check-accepted")]
        public string CreditCheckAccepted { get; set; }

        [XmlElement("agb-accepted")]
        public string AgbAccepted { get; set; }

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

        public static ActivationOrderPrintRequestXML MapOrderToXML(ProcessDTO process, EasyPrincipal easyPrincipal)
        {
            ActivationOrderPrintRequestXML activationOrderPrintRequest = new ActivationOrderPrintRequestXML();

            activationOrderPrintRequest.AcceptEmailContactInfo = "yes"; //ask question
            activationOrderPrintRequest.CreditCheckAccepted = "no"; //ask question
            activationOrderPrintRequest.AgbAccepted = "yes"; //ask question probbaly the first 3 r linked with our BEW radios
            activationOrderPrintRequest.OrderVoid = "97564551";  //easyPrincipal.VoId; hardcoded for now it does not work with most voids
            activationOrderPrintRequest.Product = new Product();
            activationOrderPrintRequest.Product.Id = process.Orders[0].Selection.Children[0].Id;
            activationOrderPrintRequest.Product.option = new List<Option>();
            activationOrderPrintRequest.Product.option.Add(new Option() { Value = process.Orders[0].Selection.Children[0].Children[0].Id, Id = "Hardware.Modem" });      
            activationOrderPrintRequest.Product.option.Add(new Option() { Value = process.Orders[0].Selection.Children[0].Children[0].Children[0].Id, Id = "Phone.Extra" });
           
            
            activationOrderPrintRequest.Product.option.Add(new Option() { Value = "BE-DSL", Id = "Bereitstellung" });
            activationOrderPrintRequest.Product.option.Add(new Option() { Value = "KomfortanschlussFritzBox", Id = "Phone.Anschluss" });
         
            activationOrderPrintRequest.Customer = new Customer();
            activationOrderPrintRequest.Customer.Nationality = "Deutschland"; //process.Customer.Ident.Nationality; fix the value from easy3 based on DEU key in xml countries
            activationOrderPrintRequest.Customer.CustomerType = "private"; //check where do we have it
            activationOrderPrintRequest.Customer.FirstName = process.Customer.Firstname;
            activationOrderPrintRequest.Customer.LastName = process.Customer.Surname;
            activationOrderPrintRequest.Customer.Salutation = process.Customer.Salutation == Easy.Domain.Common.Enums.ESalutation.male ? Defaults.Male : Defaults.Female;
            activationOrderPrintRequest.Customer.Email = process.Customer.Email;
            activationOrderPrintRequest.Customer.ContactPhone = new ContactPhone();
            activationOrderPrintRequest.Customer.ContactPhone.AreaCode = "0"+process.Customer.MobilePhone.prefix; 
            activationOrderPrintRequest.Customer.ContactPhone.Number = process.Customer.MobilePhone.number; 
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
            activationOrderPrintRequest.Installation.LocationDetails = new LocationDetails() { BuildingType = "EFH" }; // ?????
            activationOrderPrintRequest.Billing = new Billing();
            activationOrderPrintRequest.Billing.BillingType = nameof(process.Customer.Evn.BillingType);
            activationOrderPrintRequest.Billing.PaymentType = "direct-debit";      //nameof(order.Customer.Payment.type); hmmm??
            activationOrderPrintRequest.Billing.AccountingDetail = "short";
            activationOrderPrintRequest.Billing.Iban = process.Customer.Payment.iban;
            activationOrderPrintRequest.Billing.BIC = "PBNKDEFFXXX"; // we dont transfer the bic from easy3 plus bic only to non german ???
            activationOrderPrintRequest.Marketing = new Marketing();
            activationOrderPrintRequest.Marketing.AllowDataUsage = "yes"; ////????????
            activationOrderPrintRequest.Marketing.AllowContactPhone = "no"; //????
            activationOrderPrintRequest.Marketing.AllowContactMail = "yes"; // orrr actually maybe these last 3 are our BEW hmm?

            return activationOrderPrintRequest;
        }
    }

    [Serializable()]
    public class Product
    {

        [XmlElement("id")]
        public string Id { get; set; }

        [XmlElement("option")]
        public List<Option> option { get; set; }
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
    public class Customer
    {
        [XmlElement("nationality")]
        public string Nationality { get; set; }

        [XmlElement("customer-type")]
        public string CustomerType { get; set; }

        [XmlElement("firstname")]
        public string FirstName { get; set; }

        [XmlElement("lastname")]
        public string LastName { get; set; }

        [XmlElement("salutation")]
        public string Salutation { get; set; }

        [XmlElement("email")]
        public string Email { get; set; }

        [XmlElement("contact-phone")]
        public ContactPhone ContactPhone { get; set; }

        [XmlElement("birthdate")]
        public string Birthday { get; set; }

        [XmlElement("keyword")]
        public string Keyword { get; set; }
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
        public  string AllowDataUsage { get; set; }

        [XmlElement("allow-contact-phone")]
        public string AllowContactPhone { get; set; }

        [XmlElement("allow-contact-mail")]
        public string AllowContactMail { get; set; }
    }
}
