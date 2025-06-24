namespace Light.Easy.Osf.Domain.InstalledBaseModels
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;

    public class InstalledBaseResponseModel
    {
        public Customer customer { get; set; }

        public List<ProductInventory> productInventory { get; set; }
    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class BillingAccountDetail
    {
        public string accountNumber { get; set; }

        public string BIC { get; set; }

        public string owner { get; set; }

        public string bank { get; set; }

        public string bankNumber { get; set; }

        public string paymentMethod { get; set; }
    }

    public class Account
    {
        public string id { get; set; }

        public string name { get; set; }

        public string accountType { get; set; }

        public string existingCustomerTASI { get; set; }

        public string existingCustomerTN { get; set; }

        public string paymentStatus { get; set; }

        public List<BillingAccountDetail> billingAccountDetails { get; set; }
    }

    public class Individual
    {
        public string id { get; set; }

        public string birthDate { get; set; }

        public string familyName { get; set; }

        public string givenName { get; set; }
    }

    public class EngagedParty
    {
        public Individual individual { get; set; }
    }

    public class Characteristic
    {
        public string contactType { get; set; }

        public string city { get; set; }

        public string country { get; set; }

        public string postCode { get; set; }

        public string streetName { get; set; }

        public string streetNr { get; set; }

        public string name { get; set; }

        public string value { get; set; }
    }

    public class ContactMedium
    {
        public string partyId { get; set; }

        public string mediumType { get; set; }

        public Characteristic characteristic { get; set; }
    }

    public class Customer
    {
        public string id { get; set; }

        public List<Account> account { get; set; }

        public List<EngagedParty> engagedParty { get; set; }

        public List<ContactMedium> contactMediums { get; set; }
    }

    public class ProductPrice
    {
        public double price { get; set; }

        public int tax { get; set; }

        public string priceType { get; set; }

        public string billingFrequency { get; set; }

        public int startPeriod { get; set; }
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

        public bool contractSummaryVisibility { get; set; }

        public string summaryText { get; set; }

        public string minimumContractPeriod { get; set; }

        public string minimumContractPeriodUnits { get; set; }

        public string noticePeriod { get; set; }

        public string noticeUnits { get; set; }

        // 2025-06-24 sm: removed because of exception in vvl. EO-5608
        //public List<ProductPrice> productPrice { get; set; }

        public List<Characteristic> characteristic { get; set; }

        public List<string> productVisibility { get; set; }

        public string bandwidthUpstreamMin { get; set; }

        public string bandwidthUpstreamMax { get; set; }

        public string bandwidthUpstreamAvg { get; set; }

        public string bandwidthDownstreamMin { get; set; }

        public string bandwidthDownstreamMax { get; set; }

        public string bandwidthDownstreamAvg { get; set; }

        public string bandwidthUnit { get; set; }
    }

    [DebuggerDisplay("Product: {id} Options: {options}")]
    public class Product
    {
        public string id { get; set; }

        public string name { get; set; }

        public string category { get; set; }

        public string startDate { get; set; }

        public string endDate { get; set; }

        public string familyCategory { get; set; }

        public string productSerialNumber { get; set; }

        public ProductOffering productOffering { get; set; }

        public string componentType { get; set; }

        public string model { get; set; }

        public string deviceType { get; set; }

        public List<string> phoneNumbers { get; set; }

        public EOsfProductCategory ProductCategory
        {
            get
            {
                try
                {
                    return (EOsfProductCategory)Enum.Parse(typeof(EOsfProductCategory), this.category);
                }
                catch
                {
                }

                return EOsfProductCategory.undefined;
            }
        }
    }

    public enum EOsfProductCategory
    {
        undefined = 0,
        Tariff,
        Option,
        Promotion,
        FN_Option,
        Discount,
        access_technology,
        Goody,
        Hardware
    }

    [DebuggerDisplay("Product: {id}")]
    public class ProductInventory
    {
        public string id { get; set; }

        public string partyId { get; set; }

        public string productLineCategory { get; set; }

        public List<Product> products { get; set; }

        public List<string> bundleEntitles { get; set; }
    }
}
