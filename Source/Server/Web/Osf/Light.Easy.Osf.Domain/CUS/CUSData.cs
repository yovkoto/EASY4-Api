namespace Light.Easy.Osf.Domain.CUS
{
    using System;
    using System.Runtime.Serialization;
    using System.Text.Json.Serialization;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc.ModelBinding;

    public class CUSData : IOsfRequestModel
    {
        private string Originator = "easyportal";
        public string originator
        {
            get => Originator;
            set => Originator = value;
        }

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
        public Guid operationId
        {
            get => CorrelationId;
            set => CorrelationId = value;
        }

        [BindNever] // not be shown in swagger
        [IgnoreDataMember] // not serialize in parameters body
        public Guid? parentOperationId { get; set; } = null;
    }
}
