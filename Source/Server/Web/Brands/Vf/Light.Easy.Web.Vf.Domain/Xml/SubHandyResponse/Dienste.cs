namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using System.Xml.Serialization;
    using System;

    [Serializable()]
    public class Dienste
    {
        [XmlElement("Dienste")]
        public ePOSDienste DiensteList { get; set; }
    }
}
