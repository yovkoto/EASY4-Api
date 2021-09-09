namespace Light.Easy.Osf.Domain.CustomerSearchModels
{
    using Light.Easy.Osf.Domain.Common;
    using Light.Easy.Osf.Domain.Common.Enums;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using System.Text;

    public class CustomerLegacyRequestModel : IOsfRequestModel
    {
        [IgnoreDataMember]
        public string Uid { get; set; } = nameof(CustomerLegacyRequestModel);

        public string id { get; set; }

        public string correlationId { get; set; }

        public string originator { get; set; }

        public string accountName { get; set; }

        public string subscriberNumber { get; set; }

        public string equipmentNumber { get; set; }

        public string phoneNumber { get; set; }

        public string barCode { get; set; }

        public string deviceId { get; set; }

        public string givenName { get; set; }

        public string familyName { get; set; }

        public string birthDate { get; set; }

        public string street { get; set; }

        public string city { get; set; }

        public string postalCode { get; set; }

        public string Street1 { get; set; }
    }
}
