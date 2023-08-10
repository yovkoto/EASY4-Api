namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation
{
    using Light.Easy.Domain.Common.Enums;
    using System.Xml.Serialization;
    using System;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer;

    [Serializable()]
    public class ContactMedium
    {
        public string contactName { get; set; }

        public FixedNetPhoneNumber fixedNetPhoneNumber { get; set; }

        public MobilePhoneNumber mobilePhoneNumber { get; set; }

        public string emailAddress { get; set; }

        public static void FromTel(ContactMedium target, Tel tel)
        {
            target.mobilePhoneNumber = null;
            target.fixedNetPhoneNumber = null;

            if (tel.telType == ETelType.mobile)
            {
                target.mobilePhoneNumber = new MobilePhoneNumber()
                {
                    prefix = tel.prefix.TrimStart(new Char[] { '0' }),
                    localNumber = tel.number
                };
            }
            else
            {
                target.fixedNetPhoneNumber = new FixedNetPhoneNumber()
                {
                    areaCode = tel.prefix.TrimStart(new Char[] { '0' }),
                    localNumber = tel.number
                };
            }
        }

        [XmlElement(ElementName = "serialNumber", IsNullable = false)]
        public string serialNumber { get; set; }
    }
}
