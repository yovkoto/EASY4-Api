namespace Light.Easy.Osf.Domain.Lead.Request.App
{
    using System;
    using System.Collections.Generic;

    public class UpdateLeadAppRequest
    {
        public string CurrentSalesUnitId { get; set; }

        public DateTime? FollowUp { get; set; }

        public DateTime? BirthDate { get; set; }

        public string Description { get; set; }

        public string OrderId { get; set; }

        public DateTime? CloseDate { get; set; }

        public string DiscardReason { get; set; }

        public string Status { get; set; }

        public List<ProductInterest> ProductInterests { get; set; }
    }
}
