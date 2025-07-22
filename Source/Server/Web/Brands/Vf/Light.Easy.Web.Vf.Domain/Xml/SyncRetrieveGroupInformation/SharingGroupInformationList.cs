namespace Light.Easy.Web.Vf.Domain.Xml.SyncRetrieveGroupInformation
{
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi;
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [Serializable]
    public class SharingGroupInformationList
    {
        [XmlElement("sharingGroupInformation")]
        public List<PartnerGroup> groups { get; set; }
    }
}
