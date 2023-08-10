namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation.Product
{
    using System;

    [Serializable()]
    public class ResponseStatusMilestone
    {
        public string identifier { get; set; }
        public string description { get; set; }
        public string shortDescription { get; set; }
        public string status { get; set; }
        public DateTime timestamp { get; set; }
        public bool isFinal { get; set; }

        public string milestoneIdentifier { get; set; }
        public string milestoneDescription { get; set; }
        public string milestoneStatus { get; set; }
    }
}
