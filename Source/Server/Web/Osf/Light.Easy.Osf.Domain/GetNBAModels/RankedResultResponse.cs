namespace Light.Easy.Osf.Domain.GetNBAModels
{
    using Light.Easy.Osf.Domain.getNBAModels;

    public class RankedResultResponse
    {
        public string CustomerID { get; set; }

        public string ContainerName { get; set; }

        public string Channel { get; set; }

        public string Direction { get; set; }

        public string Name { get; set; }

        public string Issue { get; set; }

        public string Group { get; set; }

        public string CampaignID { get; set; }

        public string InteractionID { get; set; }

        public int CommissionPoints { get; set; }

        public string VOID { get; set; }

        public string NBAOfferID { get; set; }

        public OriginAccount OriginAccount { get; set; }
    }
}
