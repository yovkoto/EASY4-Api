namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData
{
    using System;

    [Serializable]
    public class DslAvailabilityCheckResult : AvailabiliyProductStatus
    {
        public BandwidthNotDetermined bandwidthNotDetermined { get; set; }
    }
}
