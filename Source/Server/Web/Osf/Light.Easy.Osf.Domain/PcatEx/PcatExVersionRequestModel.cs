namespace Light.Easy.Osf.Domain.PcatEx
{
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using System;
    using System.Runtime.Serialization;

    public class PcatExVersionRequestModel : IOsfRequestModel
    {
        [IgnoreDataMember]
        public Guid operationId { get; set; } = Guid.NewGuid();

        [IgnoreDataMember]
        public Guid? parentOperationId { get; set; }

        public string correlationId { get; set; }

        public string originator { get; set; }

        public string osfChannel { get; set; }

        public bool External { get; set; }
       // public string lineOfBusiness { get; set; }????? missing
    }
}
