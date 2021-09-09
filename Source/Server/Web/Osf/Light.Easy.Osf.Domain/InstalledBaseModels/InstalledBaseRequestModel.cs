namespace Light.Easy.Osf.Domain.InstalledBaseModels
{
    using Light.Easy.Osf.Domain.Common;
    using Light.Easy.Osf.Domain.Common.Enums;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using System.Text.Json.Serialization;

    public class InstalledBaseRequestModel : IOsfRequestModel
    {
        [IgnoreDataMember]
        public string Uid { get; set; } = nameof(InstalledBaseRequestModel);

        public string originator { get; set; }

        public string correlationId { get; set; }

        public string osfCustomerId { get; set; }
    }
}
