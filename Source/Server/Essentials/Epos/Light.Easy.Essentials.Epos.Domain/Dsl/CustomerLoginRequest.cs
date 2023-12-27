namespace Light.Easy.Essentials.Epos.Domain.Dsl
{
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml.Serialization;

    [Serializable]
    [XmlRoot(ElementName = "requests")]
    // [ApiXmlNamespace(namespaces = "xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\";xsi:noNamespaceSchemaLocation=\"ENG_SYNC_FIXEDNET_CUSTDATA_REQ_2011_002.xsd\"")]
    public class CustomerLoginRequest : DslEposModel
    {
        public CustomerLoginRequest()
        {
            this.NoNamespaceSchemaLocation = Constants.XmlNamespaces.CustomerLoginRequestType;
        }

        [XmlAttribute(AttributeName = "noNamespaceSchemaLocation", Namespace = Constants.XmlNamespaces.DefaultXmlSchema)]
        public string NoNamespaceSchemaLocation { get; set; }

        public FixedNetGetCustomerData syncFixedNetGetCustomerData { get; set; }

        public string GetContractRequestId()
        {
            return this.syncFixedNetGetCustomerData.orderId;
        }

        public override IBaseInner GetInner() => this.syncFixedNetGetCustomerData;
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
