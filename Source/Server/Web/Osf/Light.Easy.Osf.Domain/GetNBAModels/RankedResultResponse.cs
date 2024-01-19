namespace Light.Easy.Osf.Domain.GetNBAModels
{
    using Light.Easy.Osf.Domain.getNBAModels;

    public class RankedResultResponse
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

        public int CommissionPoints { get; set; }

        public string Void { get; set; }

        public string NbaOfferId { get; set; }

        public OriginAccount OriginAccount { get; set; }
    }
}
