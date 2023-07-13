namespace Light.Easy.Osf.Domain.CustomerSearchModels
{
    using System.Collections.Generic;
    using Light.Easy.Osf.Domain.Common;

    public class CustomerLegacyResponseModel
    {
        public IEnumerable<CustomerLegacy> customers { get; set; }
    }

    public class CustomerLegacy
    {
        public string id { get; set; }

        public IEnumerable<AccountLegacy> account { get; set; }

        public IEnumerable<ContactMedium> contactMedium { get; set; }

        public IEnumerable<EngagedParty> engagedParty { get; set; }
    }

    public class AccountLegacy : Account
    {
        public string state { get; set; }
    }
}
