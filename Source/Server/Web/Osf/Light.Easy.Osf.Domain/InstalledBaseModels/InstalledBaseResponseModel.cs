namespace Light.Easy.Osf.Domain.InstalledBaseModels
{
    using System.Collections.Generic;

    public class InstalledBaseResponseModel
    {
        public Customer Customer { get; set; }

        public IEnumerable<ProductInventory> ProductInventory { get; set; }
    }

    public class ProductInventory
    {
        public string Id { get; set; }

        public string PartyId { get; set; }

        public string ProductLineCategory { get; set; }

        public IEnumerable<Product> Products { get; set; }
    }

    public class Product
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Category { get; set; }

        public string BillingFrequency { get; set; }

        public string NonStandardRate { get; set; }

        public string StartDate { get; set; }

        public ProductOffering ProductOffering { get; set; }
    }

    public class ProductOffering
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string Category { get; set; }

        public string AttributeSet { get; set; }

        public string PackageTypeId { get; set; }

        public int Vat { get; set; }

        public string Stack { get; set; }

        public string Status { get; set; }

        public IEnumerable<Characteristic> Characteristic { get; set; }
    }

    public class Characteristic
    {
        public string Name { get; set; }

        public string Value { get; set; }
    }

    public class Customer
    {
        public string Id { get; set; }

        public IEnumerable<Account> Account { get; set; }

        public IEnumerable<EngagedParty> EngagedParty { get; set; }
    }

    public class Account
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string AccountType { get; set; }

        public string State { get; set; }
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
}
