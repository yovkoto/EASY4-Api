namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData
{
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [Serializable]
    public class SyncFixedNetGetCustomerData
    {
        public string orderId { get; set; }

        public CustomerGetResponseStatus responseStatus { get; set; }

        public DslAvailabilityCheckResult dslAvailabilityCheckResult { get; set; }

        public GetPossiblePromotionsResult getPossiblePromotionsResult { get; set; }

        public RadioAvailabilityCheckResult radioAvailabilityCheckResult { get; set; }

        public string voId { get; set; }

        public CustomerInformation.CustomerInformation customerInformation { get; set; }

        public string lineType { get; set; }

        //[XmlElement("dslAvailability")]
        //public AvailabilityResponseC availability { get; set; } //v.g. keep might come in handy

        [XmlElement]
        public List<PossiblePromotion> possiblePromotion { get; set; }

        public AnswerInfo GetInfo() => new AnswerInfo()
        {
            status = EActivationRequestStatus.done,
            Info = JsonConvert.SerializeObject(CustomerUi.FromDsl(this, null))
        };
    }
}
