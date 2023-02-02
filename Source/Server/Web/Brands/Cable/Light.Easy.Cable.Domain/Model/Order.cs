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
            public string areaCode { get; set; }
            public string extension { get; set; }
        }

        public class PhoneNumbers
        {
            public MobilePhoneNumber privatePhoneNumber { get; set; } = null;
            public MobilePhoneNumber mobilePhoneNumber { get; set; }
            public string callBackTime { get; set; }
        }

        public class Person
        {
            public Name name { get; set; }
            public string email { get; set; }
            public string birthday { get; set; }
            public PhoneNumbers phoneNumbers { get; set; }
        }

        public class Address
        {
            public string zipcode { get; set; }
            public string city { get; set; }
            public string district { get; set; }
            public string street { get; set; }
            public string houseNumber { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string houseNumberExtra { get; set; }
        }

        public class BillingAddress
        {
            public Name name { get; set; }
            public Address address { get; set; }
        }

        public class AccountHolder
        {
            public Name name { get; set; }
            public Address address { get; set; }
            public string email { get; set; }
        }

        public class Payment
        {
            public string iban { get; set; }
            public string mandateType { get; set; }
        }

        public class Billing
        {
            public BillingAddress billingAddress { get; set; }
            public AccountHolder accountHolder { get; set; }
            public Payment payment { get; set; }
        }

        public class PostalAddress
        {
            public string zipcode { get; set; }
            public string city { get; set; }
            public string district { get; set; }
            public string street { get; set; }
            public string houseNumber { get; set; }

            public string houseNumberExtra { get; set; }
        }

        public class DeliveryAddress
        {
            public Name name { get; set; }
            public PostalAddress postalAddress { get; set; }
        }

        public class Delivery
        {
            public string deliveryDate { get; set; }
            public DeliveryAddress deliveryAddress { get; set; }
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

            public string type { get; set; } = null;
            public string metaname { get; set; }
            public string selected { get; set; }
            public bool available { get; set; }
            public List<object> excludes { get; set; }
            public bool isAllowedByPreconditions { get; set; }
            public object productCode { get; set; } = null;
            public bool mandatory { get; set; }
            public List<Price> prices { get; set; }
            public List<Element> elements { get; set; }
            private Dictionary<string, PortfolioProperty> _properties { get; set; } = new Dictionary<string, PortfolioProperty>();

            [JsonProperty(PropertyName = "properties")]
            [JsonConverter(typeof(EmptyArrayOrDictionaryConverter))]
            public Dictionary<string, PortfolioProperty> properties
            {
                get { return this._properties; }
                set
                {
                    this._properties = value;
                    this.type = GetelementType();
                }
            }
            public PortfolioProperty GetProperty(string key)
            {
                var p = this.properties.Where(x => x.Key == key).FirstOrDefault();
                return p.Value;
            }
            //public List<object> properties { get; set; }
            public string name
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
            public object type { get; set; }
            public string metaname { get; set; }
            public string selected { get; set; }
            public bool available { get; set; }
            public object excludes { get; set; }
            public bool isAllowedByPreconditions { get; set; }
            public object productCode { get; set; }
            public List<Price> prices { get; set; }
            public List<Element> elements { get; set; }
            public Properties properties { get; set; }
            public string name { get; set; }
        }

        public class Selection
        {
            public List<Portfolio> portfolio { get; set; }

            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public NumberPorting numberPorting { get; set; }
        }

        public class Private
        {
            public Customer customer { get; set; }
            public Selection selection { get; set; }
        }

        public class NumberPorting
        {
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public HandDataInLater handDataInLater { get; set; }

            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public PortingInformation portingInformation { get; set; }

            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public CancelContractWithoutPorting cancelContractWithoutPorting { get; set; }

            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public CancelCarrierContract cancelCarrierContract { get; set; }

            //[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            //public CarrierIdentification carrierIdentification { get; set; }

            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public PortingSubscriber subscriber { get; set; }
        }

        public class Cable
        {
            public VendorIdentification vendorIdentification { get; set; }
            public Private Private { get; set; }
        }
        public class ContractSummary
        {
            public string contractSummaryId { get; set; }
            public bool readContractSummary { get; set; }
        }

        public class PortingSubscriber
        {
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public Subscriber additionalSubscriber { get; set; }

            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public Subscriber alternativeSubscriber { get; set; }
        }

        public class Subscriber
        {
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public Name name { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public PostalAddress address { get; set; }
        }

        public class Agreements
        {
            public bool readAgb { get; set; }
            public ContractSummary contractSummary { get; set; }
        }


        public class Order
        {
            public Cable cable { get; set; }
            public Agreements agreements { get; set; }
        }

        public class Root
        {
            public Order order { get; set; }
        }

        public class MarketingPermissions
        {
            public int version { get; set; }
            public List<string> granted { get; set; }
        }
    }


    public class Cable
    {
        public string filename { get; set; }
        public string data { get; set; }
    }

    public class OrderDocumentsBase
    {
        public OrderDocuments orderDocuments { get; set; }
        public class OrderDocuments
        {
            public List<Cable> cable { get; set; }
        }
    }
}


