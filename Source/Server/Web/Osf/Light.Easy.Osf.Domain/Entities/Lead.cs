namespace Light.Easy.Osf.Domain.Entities
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using System;

    public class Lead : BaseEntityCreatedChanged<Guid>
    {
        public string RequestId { get; set; }

        public string Username { get; set; }

        public string Msisdn { get; set; }

        public Guid? ProcessId { get; set; }

        public ELeadSource LeadSource { get; set; }
    }
}