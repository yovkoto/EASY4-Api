namespace Light.Easy.Osf.Domain.InstalledBaseModels
{
    using System.Collections.Generic;
    using Light.Easy.Osf.Domain.Common;

    public class InstalledBaseResponseModel
    {
        public Customer customer { get; set; }

        public IEnumerable<ProductInventory> productInventory { get; set; }
    }

    public class ProductInventory
    {
        public string id { get; set; }

        public string partyId { get; set; }

        public string productLineCategory { get; set; }

        public IEnumerable<Product> products { get; set; }
    }

    public class Product
    {
        public string id { get; set; }

        public string name { get; set; }

        public string description { get; set; }

        public string category { get; set; }

        public string billingFrequency { get; set; }

        public string nonStandardRate { get; set; }

        public string startDate { get; set; }

        public ProductOffering productOffering { get; set; }
    }

    public class ProductOffering
    {
        public string id { get; set; }

        public string name { get; set; }

        public string category { get; set; }

        public string attributeSet { get; set; }

        public string packageTypeId { get; set; }

        public int vat { get; set; }

        public string stack { get; set; }

        public string status { get; set; }

        public IEnumerable<Characteristic> characteristic { get; set; }
    }

    public class Characteristic
    {
        public string name { get; set; }

        public string value { get; set; }
    }

    public class Customer
    {
        public string id { get; set; }

        public IEnumerable<Account> account { get; set; }

        public IEnumerable<EngagedParty> engagedParty { get; set; }
    }

    public class Account
    {
        public string id { get; set; }

        public string name { get; set; }

        public string accountType { get; set; }

        public string state { get; set; }

        public string existingCustomerTASI { get; set; }

        public string existingCustomerTN { get; set; }
    }
}
