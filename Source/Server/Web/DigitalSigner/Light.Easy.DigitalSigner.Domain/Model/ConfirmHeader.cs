namespace Light.Easy.DigitalSigner.Domain.Model
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml.Serialization;
    using Light.Easy.Domain.Common.Utils;

    [Serializable]
    public class ConfirmHeader
    {
        [XmlElement("Session")]
        public ConfirmSession Session { get; set; }

        /// <summary>
        /// Will serialize the instance to XML.
        /// </summary>
        /// <returns>Base64 string.</returns>
        public override string ToString()
        {
            var all = this.Serialize();
            var p1 = all.IndexOf("<Session>");
            var p2 = all.IndexOf("</Session>");

            all = all.Substring(p1, p2 - p1 + 10);

            return Convert.ToBase64String(Encoding.ASCII.GetBytes(all));
        }
    }
}
