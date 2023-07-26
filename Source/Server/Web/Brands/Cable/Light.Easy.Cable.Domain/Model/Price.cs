namespace Light.Easy.Cable.Domain.Model
{
    using System.Text.Json.Serialization;

    public enum EPriceType
    {
        undefined = 0,
        MONTHLY = 1,
        ONCE = 2
    }

    public class Price
    {
        public double amount { get; set; }

        public string billingFrequency { get; set; }

        public int? periodStart { get; set; }

        public int? periodEnd { get; set; }

        [JsonIgnore]
        public EPriceType type
        {
            get
            {
                if (this.billingFrequency == EPriceType.MONTHLY.ToString())
                {
                    return EPriceType.MONTHLY;
                }

                if (this.billingFrequency == EPriceType.ONCE.ToString())
                {
                    return EPriceType.ONCE;
                }

                return EPriceType.undefined;
            }
        }
    }

}
