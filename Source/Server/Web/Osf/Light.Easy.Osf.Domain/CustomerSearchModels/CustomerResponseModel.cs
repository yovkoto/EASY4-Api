namespace Light.Easy.Osf.Domain.CustomerSearchModels
{
    using Light.Easy.Domain.Shared.Models.Base;
    using Light.Easy.Osf.Domain.Common;
    using System.Collections.Generic;

    public class CustomerResponseModel : OsfErrorRequestModel
    {
        public IEnumerable<Customer> Customers { get; set; }
    }

    public class Customer
    {
        public string Id { get; set; }

        public IEnumerable<Account> Account { get; set; }

        public IEnumerable<ContactMedium> ContactMedium { get; set; }

        public IEnumerable<EngagedParty> EngagedParty { get; set; }

        public IEnumerable<PaymentMethod> PaymentMethod { get; set; }
    }

    public class ContactMedium
    {
        public string MediumType { get; set; }

        public IEnumerable<Characteristic> Characteristic { get; set; }
    }

    public class Characteristic
    {
        public string Id { get; set; }

        public string City { get; set; }

        public string PostCode { get; set; }

        public string Street1 { get; set; }

        public string Street2 { get; set; }

        public string ContactType { get; set; }

        public string PhoneNumber { get; set; }
    }

    public class Account
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string AccountType { get; set; }

        public EAccountType Type
        {
            get
            {
                if (this.Name != null)
                {
                    string s = this.Name.ToLower();

                    if (s == "mobile")
                    {
                        return EAccountType.Mobile;
                    }
                    else if (s == "fixed")
                    {
                        return EAccountType.Fixed;
                    }
                    else if (s == "cable")
                    {
                        return EAccountType.Cable;
                    }
                    else
                    {
                        return EAccountType.Undefined;
                    }
                }

                return EAccountType.Undefined;
            }
        }
    }

    public enum EAccountType
    {
        Undefined,
        Mobile,
        Fixed,
        Cable
    }

    public class PaymentMethod : BaseModel<string>
    {
        public string id { get; set; }

        public string name { get; set; }
    }
}
