namespace Light.Easy.Web.Vf.Domain.Xml.Subhandy.Errors
{
    using Light.Easy.Web.Vf.Domain.Xml.Subhandy;
    using System;
    using System.Xml.Serialization;

    [Serializable]
    public class ValidationError
    {
        [XmlElement(ElementName = "ZumindestEinerFolgenderFehlerMussBehobenWerden")]
        public AtLeastOne AtLeastOne { get; set; }
    }
}
