namespace Light.Easy.Web.Vf.Domain.Xml.Subhandy
{
    using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;
    using System.Xml.Serialization;
    using System;

    [Serializable, XmlRoot("ZumindestEinerFolgenderFehlerMussBehobenWerden")]
    public class AtLeastOne
    {
        [XmlElement("Validierung")]
        public Validation Validation { get; set; }
    }
}
