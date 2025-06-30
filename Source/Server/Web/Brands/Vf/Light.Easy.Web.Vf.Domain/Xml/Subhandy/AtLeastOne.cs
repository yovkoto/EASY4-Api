namespace Light.Easy.Web.Vf.Domain.Xml.Subhandy
{
    using System;
    using System.Xml.Serialization;
    using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;

    [Serializable, XmlRoot("ZumindestEinerFolgenderFehlerMussBehobenWerden")]
    public class AtLeastOne
    {
        [XmlElement("Validierung")]
        public Validation Validation { get; set; }
    }
}
