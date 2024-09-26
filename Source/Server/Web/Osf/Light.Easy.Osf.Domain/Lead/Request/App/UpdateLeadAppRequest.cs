namespace Light.Easy.Osf.Domain.Lead.Request.App
{
    using System;

    public class UpdateLeadAppRequest
    {
        public string LeadId { get; set; }

        public string CurrentSalesUnitId { get; set; }

        public DateTime? FollowUp { get; set; }

        public string NextAction { get; set; }

        public string Provider { get; set; }

        public double? MonthlyRate { get; set; }

        public DateTime? ProvisionEnd { get; set; }

        public DateTime? BirthDate { get; set; }

        public string Description { get; set; }

        public string OrderId { get; set; }

        public DateTime? CloseDate { get; set; }

        public string DiscardReason { get; set; }

        public string Status { get; set; }
    }
}
