namespace Light.Easy.Osf.Domain.CUS
{
    using System;
    using System.Runtime.Serialization;
    using Light.Easy.Osf.Domain.Base;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc.ModelBinding;

    public class CUSData : BaseOsfRequestModel
    {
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
        public new Guid OperationId
        {
            get => this.CorrelationId;
            set => this.CorrelationId = value;
        }
    }
}
