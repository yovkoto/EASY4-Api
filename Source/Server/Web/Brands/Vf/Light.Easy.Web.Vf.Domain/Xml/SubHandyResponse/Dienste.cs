namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using System;
    using System.Xml.Serialization;

    [Serializable()]
    public class Dienste
    {
        [XmlElement("Dienste")]
        public ePOSDienste DiensteList { get; set; }
    }
}
