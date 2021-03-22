namespace Light.Easy.Domain.Shared.Models.Selections
{
    using Light.Easy.Domain.Shared.Models.Base;
    using System.Collections.Generic;

    public class Selection : BaseModel<string>
    {
        public string type { get; set; }

        public string description { get; set; }

        public List<ResponseSelectionPrices> prices { get; set; } = new List<ResponseSelectionPrices>();
    }
}