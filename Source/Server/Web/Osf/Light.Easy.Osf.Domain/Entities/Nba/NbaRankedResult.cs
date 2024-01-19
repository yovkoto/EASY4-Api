namespace Light.Easy.Osf.Domain.Entities.Nba
{
    public class NbaRankedResult
    {
        public string CustomerId { get; set; }

        public string ContainerName { get; set; }

        public string Channel { get; set; }

        public string Direction { get; set; }

        public string Name { get; set; }

        public string Issue { get; set; }

        public string Group { get; set; }

        public string CampaignId { get; set; }

        public string InteractionId { get; set; }

        public int ComissionPoints { get; set; }

        public string Void { get; set; }

        public string NBAOfferID { get; set; }

        public NbaAccountInfo OriginAccount { get; set; }
    }
}
