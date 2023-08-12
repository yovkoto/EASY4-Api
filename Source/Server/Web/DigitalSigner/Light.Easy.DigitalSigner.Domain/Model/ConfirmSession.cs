namespace Light.Easy.DigitalSigner.Domain.Model
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml.Serialization;

    public class ConfirmSessionParam
    {
        [XmlElement("key")]
        public string Key { get; set; }

        [XmlElement("value")]
        public string Value { get; set; }
    }

    public class ConfirmSessionDocument
    {
        [XmlElement("identifier")]
        public string Identifier { get; set; }

        [XmlElement("status")]
        public string Status { get; set; }

        [XmlArray("pageNames")]
        [XmlArrayItem("pageName")]
        public List<string> PageNames { get; set; }
    }

    public class ConfirmSession
    {
        [XmlElement("sessionId")]
        public string SessionId { get; set; }

        [XmlElement("sessionDate")]
        public string SessionDate { get; set; }

        [XmlArray("params")]
        [XmlArrayItem("param")]
        public List<ConfirmSessionParam> Params { get; set; }

        [XmlArray("documents")]
        [XmlArrayItem("document")]
        public List<ConfirmSessionDocument> Documents { get; set; }
    }
}
