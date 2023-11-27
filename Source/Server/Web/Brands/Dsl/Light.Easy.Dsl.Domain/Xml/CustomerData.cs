namespace Light.Easy.Dsl.Domain.Xml
{
    using System;
    using System.Xml.Serialization;

    [Serializable]
    public class CustomerData
    {
        public string userPassword { get; set; }

        public DataProtection dataProtection { get; set; }

        public string identityCardNumber { get; set; }

        public string foreignIdentityCardNumber { get; set; }

        public BillingAccount billingAccount { get; set; }

        public CustomerToBe customerToBe { get; set; }
    }

    [Serializable]
    public class CustomerExistingData
    {
        public string userPassword { get; set; }

        public DataProtectionEmpty dataProtection { get; set; }

        public string identityCardNumber { get; set; }

        public string foreignIdentityCardNumber { get; set; }

        public BillingExistingAccount billingAccount { get; set; }

        public CustomerAsIs customerAsIs { get; set; }

        public CustomerToBe customerToBe { get; set; }
    }

    [Serializable]
    public class DataProtection
    {
        public bool marketingPhoneIndicator { get; set; }

        public bool marketingUseDataIndicator { get; set; }
    }

    [Serializable]
    public class DataProtectionEmpty
    {
    }

    [Serializable]
    public class CustomerToBe
    {
        public PrivateCustomer mainPrivateCustomer { get; set; }

        public BusinessCustomer businessCustomer { get; set; }

        public SohoCustomer soHoCustomer { get; set; }
    }

    [Serializable]
    public class PrivateCustomer
    {
        public Customer individual { get; set; }

        public ContactMedium contactMedium { get; set; }

        public Address address { get; set; }
    }

    [Serializable]
    public class SohoCustomer
    {
        public OrganizationDSLSoHO organization { get; set; }

        public ContactMedium contactMedium { get; set; }

        public Address address { get; set; }
    }

    [Serializable]
    public class OrganizationDSLSoHO
    {
        public string name { get; set; }

        public string incorporation { get; set; }

        public ContactPersonSoHo contactPerson { get; set; }
    }

    [Serializable]
    public class ContactPersonSoHo
    {
        public Customer individual { get; set; }

        public Address address { get; set; }
    }

    [Serializable]
    public class BusinessCustomer
    {
        public OrganizationDSL organization { get; set; }

        public ContactMedium contactMedium { get; set; }

        public Address address { get; set; }
    }

    [Serializable]
    public class OrganizationDSL
    {
        public string salutation { get; set; }

        public string name { get; set; }

        [XmlElement(ElementName = "organizationSuffixName", IsNullable = false)]
        public string organizationSuffixName { get; set; }

        public string incorporationNumber { get; set; }

        public string incorporation { get; set; }

        public string incorporationCityName { get; set; }
    }

    [Serializable]
    public class Customer
    {
        public string salutation { get; set; }

        public string forename { get; set; }

        public string name { get; set; }

        public string birthDate { get; set; }

        [XmlElement(ElementName = "roleId", IsNullable = false)]
        public string roleId { get; set; }
    }

    [Serializable]
    public class ContactMedium
    {
        public string contactName { get; set; }

        public FixedNetPhoneNumber fixedNetPhoneNumber { get; set; }

        public MobilePhoneNumber mobilePhoneNumber { get; set; }

        public string emailAddress { get; set; }

        // public static void FromTel(ContactMedium target, Tel tel)
        // {
        //     target.mobilePhoneNumber = null;
        //     target.fixedNetPhoneNumber = null;
        //     if (tel.telType == ETelType.mobile)
        //     {
        //         target.mobilePhoneNumber = new MobilePhoneNumber()
        //         {
        //             prefix = tel.prefix.TrimStart(new Char[] { '0' }),
        //             localNumber = tel.number
        //         };
        //     }
        //     else
        //     {
        //         target.fixedNetPhoneNumber = new FixedNetPhoneNumber()
        //         {
        //             areaCode = tel.prefix.TrimStart(new Char[] { '0' }),
        //             localNumber = tel.number
        //         };
        //     }
        // }
        [XmlElement(ElementName = "serialNumber", IsNullable = false)]
        public string serialNumber { get; set; }
    }

    [Serializable]
    public class MobilePhoneNumber
    {
        public string prefix { get; set; }

        public string localNumber { get; set; }

        public string ToString(string separator = "")
        {
            return string.Format("{0}{1}{2}", this.prefix, separator, this.localNumber);
        }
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
}
