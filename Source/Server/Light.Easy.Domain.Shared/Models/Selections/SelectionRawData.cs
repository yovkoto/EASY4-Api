namespace Light.Easy.Domain.Shared.Models.Selections
{
    public class SelectionRawData
    {
        public string id { get; set; }

        public string packageSubtypeId { get; set; }

        public decimal maf { get; set; }

        public int minimumContractDuration { get; set; }

        public string priceRepeated { get; set; }

        public string priceSliding { get; set; }

        public string description { get; set; }

        public string type { get; set; }

        public string displayNameCart { get; set; }

        public decimal? price { get; set; }
    }
}