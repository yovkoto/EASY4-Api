namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using Light.Easy.Domain.Common.Extensions;
    using System.Xml.Serialization;
    using System;

    [Serializable()]
    public class SubsidyEligibilityStatus
    {
        public string EligibilityType { get; set; }
        public string EligibilityName { get; set; }
        public int EligibilityIndex { get; set; }
        public string EligibilityNextSubsidyDate { get; set; }

        public EligibilityStatus EligibilityStatus { get; set; }

        public string NEYInlifeSOCEndDate { get; set; }

        [XmlIgnore]
        public DateTime? EligibilityDate
        {
            get => string.IsNullOrEmpty(EligibilityNextSubsidyDate) || !EligibilityNextSubsidyDate.IsDate() ? null : (DateTime?)DateTime.Parse(EligibilityNextSubsidyDate);
        }

        [XmlIgnore]
        public DateTime? NEYInlifeSOCEndDateAsDate
        {
            get => string.IsNullOrEmpty(NEYInlifeSOCEndDate) || !NEYInlifeSOCEndDate.IsDate() ? null : (DateTime?)DateTime.Parse(NEYInlifeSOCEndDate);
        }
    }
}
