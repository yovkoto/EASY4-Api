using Light.Easy.Osf.Domain.Common;
using Light.Easy.Osf.Domain.InstalledBaseModels;
using System.Collections.Generic;
using static Light.Easy.Domain.Common.Constants.ErrorCodes.Container;

namespace Light.Easy.Osf.Domain.CUS
{
    public class CUSResponse : OsfErrorRequestModel
    {
        public CUS Response { get; set; }
    }

    public class CUS
    {
        public CustomerCUS Customer { get; set; }

        public Contract Contracts { get; set; }
    }

    public class CustomerCUS
    {
        public string Birthday { get; set; }

        public string FamilyName { get; set; }

        public string GivenName { get; set; }

        public string Iban { get; set; }

        public AddressCUS Address { get; set; }

        public Ids Ids { get; set; }
    }

    public class Ids
    {
        public List<string> Cable { get; set; }

        public List<string> Fixed { get; set; }

        public List<string> Mobile { get; set; }
    }

    public class AddressCUS
    {
        public string City { get; set; }

        public string Postcode { get; set; }

        public string Street { get; set; }

        public string Street1 { get; set; }
    }

    public class Contract
    {
        public ICollection<Mobile> Mobile { get; set; }

        public ICollection<Fixed> Fixed { get; set; }

        public ICollection<Cable> Cable { get; set; }

        public ICollection<Cable> TV { get; set; }
    }

    public class Mobile
    {
        public string CustomerId { get; set; }

        public string AccountId { get; set; }

        public string State { get; set; }

        public string ProductInventoryId { get; set; }

        public string Id { get; set; }

        public string AccountType { get; set; }

        public string Msisdn { get; set; }

        public string ProductLineCategory { get; set; }

        public string StartDate { get; set; }

        public ICollection<CusProductInventory> ProductInventory { get; set; }

        public ICollection<Product> Products { get; set; }

        public BillingAccountDetail BillingAccountDetails { get; set; }
    }

    public class Fixed : Mobile
    {

    }

    public class Cable : Mobile
    {

    }

    public class CusProductInventory
    {
        public string Id { get; set; }
        public string ProductLineCategory { get; set; }
        public List<Product> Products { get; set; }
    }

    public class Product
    {
        public string Category { get; set; }

        public string ProductId { get; set; }

        public string ProductSerialNumber { get; set; }

        public string ProductName { get; set; }

        public ProductRelationship[] ProductRelationship { get; set; }
    }

    public class ProductRelationship
    {
        public string RelationshipType { get; set; }

        public string RelationshipSubType { get; set; }
    }

    public class MsisdnCode
    {
        public string Msisdn { get; set; }
    }
}
