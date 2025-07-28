namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi;
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [Serializable()]
    [XmlRoot("Dienste")]
    public class ePOSDienste
    {
        [XmlArray("ePOSDienste")]
        [XmlArrayItem("ePOSDienst")]
        public List<ePOSDienst> Dienste { get; set; }
    }
}
