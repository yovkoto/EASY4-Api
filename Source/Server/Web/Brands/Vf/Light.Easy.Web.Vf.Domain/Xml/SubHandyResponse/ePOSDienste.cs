namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using System;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi;

    [Serializable()]
    [XmlRoot("Dienste")]
    public class ePOSDienste
    {
        [XmlArray("ePOSDienste")]
        [XmlArrayItem("ePOSDienst")]
        public List<ePOSDienst> Dienste { get; set; }
    }
}
