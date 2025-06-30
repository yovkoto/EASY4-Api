namespace Light.Easy.Web.Vf.Domain.Xml.Subhandy
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [Serializable]
    public class SubHandyContract
    {
        [XmlElement("SubHandyUndOderKundendaten")]
        public List<SubHandyResponse.SubHandyResponse> SubHandy { get; set; }
    }
}
