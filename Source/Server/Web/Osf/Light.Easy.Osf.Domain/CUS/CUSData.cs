namespace Light.Easy.Osf.Domain.CUS
{
    using System;
    using System.Runtime.Serialization;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc.ModelBinding;

    public class CUSData : IOsfRequestModel
    {
        public string Originator { get; set; } = "easyportal";

        public string GivenName { get; set; }

        public string FamilyName { get; set; }

        public string BirthDate { get; set; }

        public string Street { get; set; }

        public string Street1 { get; set; }

        public string City { get; set; }

        public string PostalCode { get; set; }

        public Guid CorrelationId = Guid.NewGuid();

        [BindNever]
        [IgnoreDataMember]
        public Guid OperationId
        {
            get => CorrelationId;
            set => CorrelationId = value;
        }

        [BindNever] // not be shown in swagger
        [IgnoreDataMember] // not serialize in parameters body
        public Guid? ParentOperationId { get; set; } = null;
    }
}
