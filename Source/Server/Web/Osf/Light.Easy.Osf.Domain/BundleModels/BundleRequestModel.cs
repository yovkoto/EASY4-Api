namespace Light.Easy.Osf.Domain.BundleModels
{
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using System.Text;

    public class BundleRequestModel : IOsfRequestModelWithOperationId
    {
        public string correlationId { get; set; }

        public string originator { get; set; }

        [IgnoreDataMember]
        public Guid operationId { get; set; } = Guid.NewGuid();

        [IgnoreDataMember]
        public Guid? parentOperationId { get; set; }
    }
}
