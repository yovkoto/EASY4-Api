namespace Light.Easy.Osf.Domain.InstalledBaseModels
{
    using Light.Easy.Osf.Domain.Common;
    using Light.Easy.Osf.Domain.Common.Enums;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using System.Text;
    using System.Text.Json.Serialization;

    public class InstalledBaseSearchRequestModel : IOsfRequestModel
    {
        [IgnoreDataMember]
        public string Uid { get; set; } = nameof(InstalledBaseSearchRequestModel);

        public string id { get; set; }

        public string originator { get; set; }

        public string correlationId { get; set; }

        public string phoneNumber { get; set; }
    }
}

