namespace Light.Easy.Web.Vf.Domain.Xml.SyncRetrieveGroupInformation
{
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels;
    using Newtonsoft.Json;
    using System;
    using System.Xml.Serialization;

    [Serializable]
    [XmlRoot("responses")]
    public class ResponseVfGroupGet
    {
        [XmlElement("syncRetrieveGroupInformation")]
        public syncRetrieveGroupInformation data { get; set; }
    }

    [Serializable]
    public class syncRetrieveGroupInformation
    {
        public string orderId { get; set; }

        public string voId { get; set; }

        public CustomerInformation CustomerInformation { get; set; }

        public AnswerStatus responseStatus { get; set; }

        public SharingGroupInformationList sharingGroupInformationList { get; set; }


        public AnswerInfo GetInfo() => new AnswerInfo()
        {
            ContractId = orderId,
            Info = JsonConvert.SerializeObject(this.sharingGroupInformationList)
        };
    }
}
