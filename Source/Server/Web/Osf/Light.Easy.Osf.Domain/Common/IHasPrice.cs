namespace Light.Easy.Osf.Domain.Common
{
    using Light.Easy.Domain.Common.Extensions;

    public class PriceArray
    {
        public decimal[] Values { get; set; }

        public int Period { get; private set; }

        public PriceArray(int contractPeriod, decimal value = 0) 
        {
            this.Period = contractPeriod;

            this.Values = ArrayExtension.Initialize<decimal>(contractPeriod, value);
        }
    }
}
