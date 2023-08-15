namespace Light.Easy.DigitalSigner.Domain.Model
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml.Serialization;

    [Serializable]
    public class ConfirmHeader
    {
        [XmlElement("Session")]
        public ConfirmSession Session { get; set; }
    }
}
