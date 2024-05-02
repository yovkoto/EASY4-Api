namespace Light.Easy.Osf.Domain.CUS
{
    using System;
    using System.Runtime.Serialization;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc.ModelBinding;

    public class CUSData : IOsfRequestModel
    {
        public string GivenName { get; set; }

        public string FamilyName { get; set; }

        public DateTime BirthDate { get; set; }

        public string Street { get; set; }

        public string Street1 { get; set; }

        public string City { get; set; }

        public string PostalCode { get; set; }

        public string originator { get; set; } = "easyportal";

        [BindNever] // not be shown in swagger
        [IgnoreDataMember] // not serialize in parameters body
        public Guid operationId { get; set; } = Guid.NewGuid();

        [BindNever] // not be shown in swagger
        [IgnoreDataMember] // not serialize in parameters body
        public Guid? parentOperationId { get; set; } = null;
    }
}
