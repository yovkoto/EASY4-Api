namespace Light.Easy.Osf.Domain.Lead.Request
{
    using System;

    public class ProductInterest
    {
        public string Key { get; set; }

        public string LeadId { get; set; }

        public string NextAction { get; set; }

        public string Provider { get; set; }

        public double? MonthlyRate { get; set; }

        public DateTime? ProvisionEnd { get; set; }
    }
}
