namespace Light.Easy.Web.Vf.Domain.Xml.SyncRetrieveGroupInformation
{
    using Light.Easy.Domain.Common.Vodafone;
    using System;

    [Serializable]
    public class CustomerInformation
    {
        public string Ban { get; set; }

        public MobileNumber SubscriberNumber { get; set; }
    }
}
