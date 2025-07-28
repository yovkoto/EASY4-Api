namespace Light.Easy.Web.Vf.Domain.Xml.Subhandy.Errors
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [Serializable]
    public class SubHandyError : BaseError
    {
        [XmlElement("Auftraege")]
        public SubHandyContract Contracts { get; set; }

        [XmlElement("SubHandyUndOderKundendaten")]
        public List<SubHandyResponse.SubHandyResponse> SubHandy { get; set; }
    }
}
