namespace Light.Easy.Cable.Domain.Model
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Linq;
    using static Light.Easy.Domain.Common.Constants;

    public class OrderBase
    {
        public Order order { get; set; }

        public MarketingPermissions marketingPermissions { get; set; }

        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class VendorIdentification
        {
            public string VendorVpkn { get; set; }

            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public int? SalesId { get; set; }
        }

        public class Name
        {
            public string Salutation { get; set; }

            public string FirstName { get; set; }

            public string LastName { get; set; }

            public static Name FromPerson(IPerson person)
            {
                return new Name()
                {
                    Salutation = person.Salutation == ESalutation.male ? SalutationDe.Mr : SalutationDe.Mrs,
                    FirstName = person.Firstname,
                    LastName = person.Surname
                };
            }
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
            public string AddressId { get; set; }

            public Person Person { get; set; }

            public Billing Billing { get; set; }

            public Delivery Delivery { get; set; }
        }

        public class Price
        {
            public double Amount { get; set; }

            public string BillingFrequency { get; set; }

            [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
            public int PeriodStart { get; set; } = 0;

            [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
            public int PeriodEnd { get; set; } = 0;

            [JsonIgnore]
            public EPriceType Type
            {
                get
                {
                    if (this.BillingFrequency == EPriceType.MONTHLY.ToString())
                        return EPriceType.MONTHLY;
                    if (this.BillingFrequency == EPriceType.ONCE.ToString())
                        return EPriceType.ONCE;

                    return EPriceType.undefined;
                }
            }
        }

        public class PropertyItem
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
            public PropertyItem NameTM { get; set; }

            [JsonProperty("SHEET_TM")]
            public PropertyItem SheetTM { get; set; }

            [JsonProperty("BUNDLE_ELEMENT")]
            public PropertyItem BundleElement { get; set; }

            [JsonProperty("SEGMENT")]
            public PropertyItem Segment { get; set; }

            [JsonProperty("CALLING_COSTS_GERMAN_MOBILE")]
            public PropertyItem CallingCosts { get; set; }

            [JsonProperty("REQUIRES")]
            public PropertyItem Requires { get; set; }

            [JsonProperty("SPEED_UPSTREAM")]
            public PropertyItem SpeedUpstram { get; set; }

            [JsonProperty("MINIMUM_CONTRACT_DURATION")]
            public PropertyItem MinimumContractDuration { get; set; }
        }

        public class Element
        {
            /// <summary>
            /// Gets the type of an element according to <see cref="PortfolioProperty.PropertyCostSheetTm"/>.
            /// </summary>
            /// <returns>devices or options.</returns>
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
                    this.Type = this.GetelementType();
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
                    {
                        return EElementType.Devices;
                    }

                    if (tm == EElementType.Optionen.ToString())
                    {
                        return EElementType.Optionen;
                    }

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

    public class Document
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
        public List<Document> Cable { get; set; }
    }
}
