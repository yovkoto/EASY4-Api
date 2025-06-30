namespace Light.Easy.Osf.Domain.CUS
{
    using Light.Easy.Osf.Domain.Base;
    using Microsoft.AspNetCore.Mvc.ModelBinding;
    using System;
    using System.Runtime.Serialization;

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
