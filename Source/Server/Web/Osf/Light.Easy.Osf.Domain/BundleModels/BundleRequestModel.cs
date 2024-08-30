namespace Light.Easy.Osf.Domain.BundleModels
{
    using System;
    using System.Runtime.Serialization;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc.ModelBinding;

    public class BundleRequestModel : IOsfRequestModel
    {
        public string Originator { get; set; } = "easyportal";

        [BindNever]
        [IgnoreDataMember]
        public Guid OperationId { get; set; } = Guid.NewGuid();

        [BindNever]
        [IgnoreDataMember]
        public Guid? ParentOperationId { get; set; } = null;
    }
}
