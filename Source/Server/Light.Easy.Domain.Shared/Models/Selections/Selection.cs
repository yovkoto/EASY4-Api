namespace Light.Easy.Domain.Shared.Models.Selections
{
    using Light.Easy.Domain.Shared.Models.Base;
    using System.Collections.Generic;

    public class Selection : BaseModel<string>
    {
        public string Type { get; set; }

        public string Description { get; set; }

        public SelectionPrice Price { get; set; } = new SelectionPrice();
    }

    public class SelectionPrice
    {
        public decimal SinglePrice { get; set; }
        public PricePerMonth PricePerMonth { get; set; }
        public List<PricePerMonth> TotalPrices { get; set; }
    }

    public class PricePerMonth
    {
        public decimal Price { get; set; }
        public int Start { get; set; }
        public int End { get; set; }
    }
}