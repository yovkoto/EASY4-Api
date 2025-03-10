namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using Light.Easy.Domain.Common.Vodafone;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.Constants;
    using System;

    [Serializable]
    public class CardMember
    {
        public string ban { get; set; }

        public EOwnerType type
        {
            get => this.memberType == "O" ? EOwnerType.owner : EOwnerType.partner;
            set => this.memberType = value == EOwnerType.owner ? "O" : "M";
        }

        /// <summary>
        /// O - owner, M - memeber
        /// </summary>
        public string memberType { get; set; }

        public MobileNumber subscriberNumber { get; set; }

        public DateTime effectiveDate { get; set; }

        public string groupTariffType { get; set; }

        public string tariffOption { get; set; }

        public string skeletonContractNumber { get; set; }
    }
}
