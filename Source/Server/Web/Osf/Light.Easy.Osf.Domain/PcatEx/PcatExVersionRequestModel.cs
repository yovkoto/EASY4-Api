namespace Light.Easy.Osf.Domain.PcatEx
{
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc.ModelBinding;
    using System;
    using System.Runtime.Serialization;

    public class PcatExVersionRequestModel : IOsfRequestModel
    {
        public string correlationId { get; set; }

        public string originator { get; set; }

        public string osfChannel { get; set; }

        public bool External { get; set; }

        [BindNever]
        //[IgnoreDataMember]
        public Guid operationId { get; set; } = Guid.NewGuid();

        [BindNever]
        //[IgnoreDataMember]
        public Guid? parentOperationId { get; set; } = null;
        // public string lineOfBusiness { get; set; }????? missing
    }
}
