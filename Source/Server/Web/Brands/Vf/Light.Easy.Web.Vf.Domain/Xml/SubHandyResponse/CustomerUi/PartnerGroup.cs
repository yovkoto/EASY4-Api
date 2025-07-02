namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [Serializable]
    public class PartnerGroup
    {
        public string groupId { get; set; }

        public int numberOfOwner { get; set; }

        public int numberOfMember { get; set; }

        public string groupName { get; set; }

        public string groupStatus { get; set; }

        public string groupType { get; set; }

        public string marketCode { get; set; }

        public DateTime effectiveDate { get; set; }

        [XmlArray("memberList")]
        [XmlArrayItem("member")]
        public List<CardMember> members { get; set; }
    }
}
