namespace Light.Easy.Osf.Domain.CustomerSearchModels
{
    using System.Collections.Generic;

    public class CustomerResponseModel
    {
        public IEnumerable<Customer> Customers { get; set; }
    }

    public class Customer
    {
        public string Id { get; set; }

        public IEnumerable<Account> Account { get; set; }

        public IEnumerable<ContactMedium> ContactMedium { get; set; }

        public IEnumerable<EngagedParty> EngagedParty { get; set; }
    }

    public class EngagedParty
    {
        public Individual Individual { get; set; }
    }

    public class Individual
    {
        public string Id { get; set; }

        public string BirthDate { get; set; }

        public string FamilyName { get; set; }

        public string GivenName { get; set; }
    }

    public class ContactMedium
    {
        public string MediumType { get; set; }

        public IEnumerable<Characteristic> Characteristic { get; set; }
    }

    public class Characteristic
    {
        public string Id { get; set; }

        public string City { get; set; }

        public string PostCode { get; set; }

        public string Street1 { get; set; }

        public string Street2 { get; set; }

        public string ContactType { get; set; }

        public string PhoneNumber { get; set; }
    }

    public class Account
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string AccountType { get; set; }
    }

}
