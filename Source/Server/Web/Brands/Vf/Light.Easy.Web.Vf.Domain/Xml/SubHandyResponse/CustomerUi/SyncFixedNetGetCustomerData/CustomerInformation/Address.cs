namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation
{
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels;
    using System;
    using System.Xml.Serialization;

    [Serializable()]
    public class Address
    {
        public static readonly string Country = "DE";

        //[XmlElement(Order = 1)]
        public string street { get; set; }

        //[XmlElement(Order = 2)]
        public string streetNumber { get; set; }

        //[XmlElement(Order = 3)]
        public string postalCode { get; set; }

        //[XmlElement(Order = 4)]
        public string city { get; set; }

        //[XmlElement(Order = 5)]
        public string country { get; set; }

        [XmlElement(ElementName = "streetNumberSuffix", IsNullable = false)]
        public string citySuffixName { get; set; }

        public static Address FromCustomerAddress(CustomerAddress address,
            bool combinedNumber = true,
            string country = null) => new Address()
            {
                street = address.street,
                city = address.city,
                postalCode = address.zip,
                streetNumber = combinedNumber ? string.Format("{0} {1}", address.nr, address.nre).Trim() : address.nr,
                country = country
            };

        public static Address FromCustomerAddressWithCountry(CustomerAddress address,
            string country,
            bool combinedNumber = true) => FromCustomerAddress(address, combinedNumber, country);
    }
}
