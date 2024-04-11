namespace Light.Easy.Essentials.Epos.Domain.Dsl
{
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using System;
    using System.Xml.Serialization;

    [Serializable]
    [XmlRoot(ElementName = "requests")]
    
    public class CustomerLoginRequest : DslEposModel
    {
        public CustomerLoginRequest()
        {
            this.NoNamespaceSchemaLocation = Constants.XmlNamespaces.CustomerLoginRequestType;
        }

        [XmlAttribute(AttributeName = "noNamespaceSchemaLocation", Namespace = Constants.XmlNamespaces.DefaultXmlSchema)]
        public string NoNamespaceSchemaLocation { get; set; }

        public FixedNetGetCustomerData syncFixedNetGetCustomerData { get; set; }

        public override Type TargetType => typeof(FixedNetGetCustomerData);

        public override IBaseInner GetInner() => this.syncFixedNetGetCustomerData;

        public override EposResult Parse(EposCacheItem item)
        {
            throw new NotImplementedException();
        }
    }

    [Serializable]
    public class FixedNetGetCustomerData : BaseInner
    {
        public object customerInformation { get; set; }

        public string requestType { get; set; }

        public string customerNumber { get; set; }

        public FixedNetPhoneNumber fixedNetPhoneNumber { get; set; }

        public PrivateCustomerData privateCustomerData { get; set; }

        public string userPassword { get; set; }
    }

    [Serializable]
    public class FixedNetPhoneNumber
    {
        public string areaCode { get; set; }

        public string localNumber { get; set; }

        public static FixedNetPhoneNumber Parse(string input, string separator = "-")
        {
            var sa = input.Split(separator);

            return new FixedNetPhoneNumber()
            {
                areaCode = sa[0],
                localNumber = sa[1]
            };
        }

        public string ToString(string separator = "")
        {
            return string.Format("{0}{1}{2}", this.areaCode, separator, this.localNumber);
        }
    }

    [Serializable]
    public class PrivateCustomerData
    {
        public string birthdate { get; set; }
    }
}
