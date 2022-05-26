namespace Light.Easy.Osf.Domain.AddressModels
{
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc.ModelBinding;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using System.Text;

    public class AddressRequestModel : IOsfRequestModel
    {

        [BindNever]
        [IgnoreDataMember]
        public Guid operationId { get; set; } = Guid.NewGuid();

        [BindNever] //not be shown in swagger
        [IgnoreDataMember] //not serialize in parameters body
        public Guid? parentOperationId { get; set; } = null;

        public string originator { get; set; } = "easyportal";

        public string street { get; set; }

        public string city { get; set; }

        public string zip { get; set; }

        public string streetNumber { get; set; }
    }
}
