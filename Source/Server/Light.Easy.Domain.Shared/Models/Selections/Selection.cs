namespace Light.Easy.Domain.Shared.Models.Selections
{
    using Light.Easy.Domain.Shared.Models.Base;
    using System.Collections.Generic;

    public class Selection : BaseModel<string>
    {
        public string type { get; set; }

        public string description { get; set; }

        public PriceInfoType prices { get; set; } = new PriceInfoType();
    }

    public class PriceInfoType
    {
        public List<SlidingPriceType> SlidingPrice { get; set; } = new List<SlidingPriceType>();

        public decimal OneTimeTotalNoTax { get; set; }

        public bool OneTimeTotalNoTaxSpecified { get; set; }

        public decimal OneTimeTotalIncTax { get; set; }
    }

    public class SlidingPriceType
    {
        public string StartingMonth { get; set; }

        public string EndMonth { get; set; }

        public decimal MonthlyPriceNoTax { get; set; }

        public bool MonthlyPriceNoTaxSpecified { get; set; }

        public decimal MonthlyPriceIncTax { get; set; }
    }

    public class RawPriceInfoType
    {
        public List<RawSlidingPriceType> SlidingPrice { get; set; } = new List<RawSlidingPriceType>();

        public decimal OneTimeTotalNoTax { get; set; }

        public bool OneTimeTotalNoTaxSpecified { get; set; }

        public decimal OneTimeTotalIncTax { get; set; }
    }

    public class RawSlidingPriceType
    {
        public Month StartingMonth { get; set; } = Month.notSet;

        public Month EndMonth { get; set; } = Month.notSet;

        public decimal MonthlyPriceNoTax { get; set; }

        public bool MonthlyPriceNoTaxSpecified { get; set; }

        public decimal MonthlyPriceIncTax { get; set; }
    }
}