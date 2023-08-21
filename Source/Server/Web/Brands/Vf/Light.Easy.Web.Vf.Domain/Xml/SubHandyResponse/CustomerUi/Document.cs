namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using Light.Easy.Domain.Common.Enums;
    using System;

    [Serializable]
    public class Document
    {
        public EDocumentType type { get; set; }

        public string name { get; set; }

        public string file { get; set; }

        public string id { get; set; }
    }
}
