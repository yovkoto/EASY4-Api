namespace Light.Easy.Osf.Domain.PcatEx
{
    using System;
    using System.Runtime.Serialization;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc.ModelBinding;

    public class PcatExVersionRequestModel : IOsfRequestModel
    {
        public string Originator { get; set; } = "easyportal";

        public string osfChannel { get; set; }

        public bool External { get; set; }

        [BindNever]
        [IgnoreDataMember]
        public Guid OperationId { get; set; } = Guid.NewGuid();

        [BindNever]
        [IgnoreDataMember]
        public Guid? ParentOperationId { get; set; } = null;

        // public string lineOfBusiness { get; set; }????? missing
    }
}
