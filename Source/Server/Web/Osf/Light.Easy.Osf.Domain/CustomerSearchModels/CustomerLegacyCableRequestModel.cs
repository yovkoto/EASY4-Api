namespace Light.Easy.Osf.Domain.CustomerSearchModels
{
    using Light.Easy.Osf.Domain.Common;
    using Light.Easy.Osf.Domain.Common.Enums;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using System.Text;

    public class CustomerLegacyCableRequestModel : IOsfRequestModel
    {
        [IgnoreDataMember]
        public string Uid { get; set; } = nameof(CustomerLegacyCableRequestModel);

        public string id { get; set; }

        public string correlationId { get; set; }

        public string originator { get; set; }

        public string deviceId { get; set; }
    }
}
