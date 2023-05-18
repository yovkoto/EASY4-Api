using Light.Easy.Domain.Common;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Light.Easy.Cable.Domain.Model
{
    public class OrderBase
    {
        public Order order { get; set; }
        public MarketingPermissions marketingPermissions { get; set; }

        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse); 
        public class VendorIdentification
        {
            public string vendorVpkn { get; set; }

            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public int? salesId { get; set; }
        }

        public class Name
        {
            public string salutation { get; set; }

            public string firstName { get; set; }

            public string lastName { get; set; }
        }

        public class MobilePhoneNumber
        {
            public string AreaCode { get; set; }

            public string Extension { get; set; }
        }

        public class PhoneNumbers
        {
            public MobilePhoneNumber PrivatePhoneNumber { get; set; } = null;

            public MobilePhoneNumber MobilePhoneNumber { get; set; }

            public string CallBackTime { get; set; }
        }

        public class Person
        {
            public Name Name { get; set; }

            public string Email { get; set; }

            public string Birthday { get; set; }

            public PhoneNumbers PhoneNumbers { get; set; }
        }

        // 2023-05-17 sm -> we have 1000 addresses
        //public class Address
        //{
        //    public string Zipcode { get; set; }

        //    public string City { get; set; }

        //    public string District { get; set; }

        //    public string Street { get; set; }

        //    public string HouseNumber { get; set; }

        //    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        //    public string HouseNumberExtra { get; set; }
        //}

        public class BillingAddress
        {
            public Name Name { get; set; }

            public Address Address { get; set; }
        }

        public class AccountHolder
        {
            public Name Name { get; set; }
            public Address Address { get; set; }
            public string Email { get; set; }
        }

        public class Payment
        {
            public string Iban { get; set; }
            public string MandateType { get; set; }
        }

        public class Billing
        {
            public BillingAddress BillingAddress { get; set; }

            public AccountHolder AccountHolder { get; set; }

            public Payment Payment { get; set; }
        }

        //public class PostalAddress
        //{
        //    public string zipcode { get; set; }
        //    public string city { get; set; }
        //    public string district { get; set; }
        //    public string street { get; set; }
        //    public string houseNumber { get; set; }
        //    public string houseNumberExtra { get; set; }
        //}

        public class DeliveryAddress
        {
            public Name Name { get; set; }
            public Address PostalAddress { get; set; }
        }

        public class Delivery
        {
            public string DeliveryDate { get; set; }
            public DeliveryAddress DeliveryAddress { get; set; }
        }

        public class Customer
        {
            public string addressId { get; set; }
            public Person person { get; set; }
            public Billing billing { get; set; }
            public Delivery delivery { get; set; }
        }

        public class Price
        {
            public double amount { get; set; }
            public string billingFrequency { get; set; }

            [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
            public int periodStart { get; set; } = 0;

            [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
            public int periodEnd { get; set; } = 0;
        }

        public class NAMETM
        {
            public string name { get; set; }
            public string displayName { get; set; }
            public string value { get; set; }
            public string displayValue { get; set; }
            public string type { get; set; }
        }

        public class SHEETTM
        {
            public string name { get; set; }
            public string displayName { get; set; }
            public string value { get; set; }
            public string displayValue { get; set; }
            public string type { get; set; }
        }

        public class Properties
        {
            [JsonProperty("NAME_TM")]
            public NAMETM NAME_TM { get; set; }

            [JsonProperty("SHEET_TM")]
            public SHEETTM SHEET_TM { get; set; }

            [JsonProperty("BUNDLE_ELEMENT")]
            public BUNDLEELEMENT BUNDLE_ELEMENT { get; set; }

            [JsonProperty("SEGMENT")]
            public SEGMENT SEGMENT { get; set; }

            [JsonProperty("CALLING_COSTS_GERMAN_MOBILE")]
            public CALLINGCOSTSGERMANMOBILE CALLING_COSTS_GERMAN_MOBILE { get; set; }

            [JsonProperty("REQUIRES")]
            public REQUIRES REQUIRES { get; set; }

            [JsonProperty("SPEED_UPSTREAM")]
            public SPEEDUPSTREAM SPEED_UPSTREAM { get; set; }

            [JsonProperty("MINIMUM_CONTRACT_DURATION")]
            public MINIMUMCONTRACTDURATION MINIMUM_CONTRACT_DURATION { get; set; }
        }

        public class Element
        {
            public string GetelementType()
            {
                var p = this.GetProperty(PortfolioProperty.PropertyCostSheetTm);

                return p == null ? Defaults.NA : p.value.ToString();
            }

            public string Type { get; set; } = null;

            public string Metaname { get; set; }

            public string Selected { get; set; }

            public bool Available { get; set; }

            public List<object> Excludes { get; set; }

            public bool IsAllowedByPreconditions { get; set; }

            public object ProductCode { get; set; } = null;

            public bool Mandatory { get; set; }

            public List<Price> Prices { get; set; }

            public List<Element> Elements { get; set; }

            private Dictionary<string, PortfolioProperty> _properties { get; set; } = new Dictionary<string, PortfolioProperty>();

            [JsonProperty(PropertyName = "properties")]
            [JsonConverter(typeof(EmptyArrayOrDictionaryConverter))]
            public Dictionary<string, PortfolioProperty> Properties
            {
                get { return this._properties; }
                set
                {
                    this._properties = value;
                    this.Type = GetelementType();
                }
            }
            public PortfolioProperty GetProperty(string key)
            {
                var p = this.Properties.Where(x => x.Key == key).FirstOrDefault();
                return p.Value;
            }

            public string Name
            {
                get
                {
                    var p = this.GetProperty(PortfolioProperty.PropertyName);
                    return p == null ? Defaults.NA : p.value.ToString();
                }
            }

            [JsonIgnore]
            public string SheetTm
            {
                get
                {
                    var p = this.GetProperty(PortfolioProperty.PropertyCostSheetTm);
                    return p == null ? Defaults.NA : p.value.ToString();
                }
            }

            [JsonIgnore]
            public EElementType ElementType
            {
                get
                {
                    string tm = this.SheetTm;

                    if (tm == EElementType.Devices.ToString())
                        return EElementType.Devices;
                    if (tm == EElementType.Optionen.ToString())
                        return EElementType.Optionen;

                    return EElementType.undefined;
                }
            }
        }
        public enum EElementType
        {
            undefined = 0,
            Optionen = 1,
            Devices = 3
        }

        public enum EPriceType
        {
            undefined = 0,
            MONTHLY = 1,
            ONCE = 2
        }

        public class SEGMENT
        {
            public string name { get; set; }
            public string displayName { get; set; }
            public string value { get; set; }
            public string displayValue { get; set; }
            public string type { get; set; }
        }

        public class MINIMUMCONTRACTDURATION
        {
            public string name { get; set; }
            public string displayName { get; set; }
            public string value { get; set; }
            public string displayValue { get; set; }
            public string type { get; set; }
        }

        public class CALLINGCOSTSGERMANMOBILE
        {
            public string name { get; set; }
            public string displayName { get; set; }
            public string value { get; set; }
            public string displayValue { get; set; }
            public string type { get; set; }
        }

        public class BUNDLEELEMENT
        {
            public string name { get; set; }
            public string displayName { get; set; }
            public string value { get; set; }
            public string displayValue { get; set; }
            public string type { get; set; }
        }

        public class REQUIRES
        {
            public string name { get; set; }
            public string displayName { get; set; }
            public string value { get; set; }
            public string displayValue { get; set; }
            public string type { get; set; }
        }

        public class SPEEDUPSTREAM
        {
            public string name { get; set; }
            public string displayName { get; set; }
            public int value { get; set; }
            public string displayValue { get; set; }
            public string type { get; set; }
        }

        public class Portfolio
        {
            public object Type { get; set; }
            public string Metaname { get; set; }
            public string Selected { get; set; }
            public bool Available { get; set; }
            public object Excludes { get; set; }
            public bool IsAllowedByPreconditions { get; set; }
            public object ProductCode { get; set; }
            public List<Price> Prices { get; set; }
            public List<Element> Elements { get; set; }
            public Properties Properties { get; set; }
            public string Name { get; set; }
        }

        public class Selection
        {
            public List<Portfolio> Portfolio { get; set; }

            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public NumberPorting NumberPorting { get; set; }
        }

        public class Private
        {
            public Customer Customer { get; set; }

            public Selection Selection { get; set; }
        }

        public class NumberPorting
        {
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public HandDataInLater HandDataInLater { get; set; }

            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public PortingInformation PortingInformation { get; set; }

            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public CancelContractWithoutPorting CancelContractWithoutPorting { get; set; }

            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public CancelCarrierContract CancelCarrierContract { get; set; }


            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public PortingSubscriber Subscriber { get; set; }
        }

        public class Cable
        {
            public VendorIdentification vendorIdentification { get; set; }
            public Private Private { get; set; }
        }

        public class ContractSummary
        {
            public string ContractSummaryId { get; set; }
            public bool ReadContractSummary { get; set; }
        }

        public class PortingSubscriber
        {
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public Subscriber AdditionalSubscriber { get; set; }

            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public Subscriber AlternativeSubscriber { get; set; }
        }

        public class Subscriber
        {
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public Name Name { get; set; }

            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public Address Address { get; set; }
        }

        public class Agreements
        {
            public bool ReadAgb { get; set; }
            public ContractSummary ContractSummary { get; set; }
        }


        public class Order
        {
            public Cable Cable { get; set; }

            public Agreements Agreements { get; set; }
        }

        public class Root
        {
            public Order Order { get; set; }
        }

        public class MarketingPermissions
        {
            public int Version { get; set; }

            public List<string> Granted { get; set; }
        }
    }


    public class Cable
    {
        public string Filename { get; set; }

        public string Data { get; set; }
    }

    public class OrderDocumentsBase
    {
        public OrderDocuments OrderDocuments { get; set; }
    }

    public class OrderDocuments
    {
        public List<Cable> Cable { get; set; }
    }
}


