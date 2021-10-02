namespace Light.Easy.Osf.Domain.CustomerSearchModels
{
    using System.Collections.Generic;
    using Light.Easy.Osf.Domain.Common;

    public class CustomerResponseModel : OsfErrorRequestModel
    {
        public IEnumerable<Customer> customers { get; set; }
    }

    public class Customer
    {
        public string id { get; set; }

        public IEnumerable<Account> account { get; set; }

        public IEnumerable<ContactMedium> contactMedium { get; set; }

        public IEnumerable<EngagedParty> engagedParty { get; set; }

        public IEnumerable<PaymentMethod> paymentMethod { get; set; }
    }

    public class ContactMedium
    {
        public string mediumType { get; set; }

        public IEnumerable<Characteristic> characteristic { get; set; }
    }

    public class Characteristic
    {
        public string id { get; set; }

        public string city { get; set; }

        public string postCode { get; set; }

        public string street1 { get; set; }

        public string street2 { get; set; }

        public string contactType { get; set; }

        public string phoneNumber { get; set; }
    }

    public class Account
    {
        public string id { get; set; }
        public string name { get; set; }
        public string accountType { get; set; }
    }

    public class PaymentMethod
    {
        public string id { get; set; }
        public string name { get; set; }
    }

}
