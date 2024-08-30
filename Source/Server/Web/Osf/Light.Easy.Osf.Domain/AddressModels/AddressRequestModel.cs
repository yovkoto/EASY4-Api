namespace Light.Easy.Osf.Domain.AddressModels
{
    using System;
    using System.Runtime.Serialization;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc.ModelBinding;

    public class AddressRequestModel : IOsfRequestModel
    {
        [BindNever]
        [IgnoreDataMember]
        public Guid OperationId { get; set; } = Guid.NewGuid();

        [BindNever] // not be shown in swagger
        [IgnoreDataMember] // not serialize in parameters body
        public Guid? ParentOperationId { get; set; } = null;

        public string Originator { get; set; } = "easyportal";

        public string street { get; set; }

        public string city { get; set; }

        public string zip { get; set; }

        public string streetNumber { get; set; }
    }
}
