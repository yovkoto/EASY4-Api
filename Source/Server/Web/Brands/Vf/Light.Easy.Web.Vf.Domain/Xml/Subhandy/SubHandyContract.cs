namespace Light.Easy.Web.Vf.Domain.Xml.Subhandy
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using System;

    [Serializable]
    public class SubHandyContract
    {
        [XmlElement("SubHandyUndOderKundendaten")]
        public List<SubHandyResponse.SubHandyResponse> SubHandy { get; set; }
    }
}
