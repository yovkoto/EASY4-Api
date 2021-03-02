using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Cable.Domain.Model
{
    public class PortfolioProperty
    {
        public string name { get; set; }
        public string displayName { get; set; }
        public object value { get; set; }
        public string displayValue { get; set; }
        public string type { get; set; }

        public static readonly string PropertyCostGerman = "CALLING_COSTS_GERMAN_LANDLINE";
        public static readonly string PropertyCostKD = "CALLING_COSTS_KD";
        public static readonly string PropertyName = "NAME_TM";
        public static readonly string PropertySegment = "SEGMENT";
        public static readonly string PropertySpeedUpstream = "SPEED_UPSTREAM";
        public static readonly string PropertyMinContractDuration = "MINIMUM_CONTRACT_DURATION";
        public static readonly string PropertySpeedDownstream = "SPEED_DOWNSTREAM";
        public static readonly string PropertyCostGermanMobile = "CALLING_COSTS_GERMAN_MOBILE";
        public static readonly string PropertyCostAbroad = "CALLING_COSTS_ABROAD";
        public static readonly string PropertyCostSheetTm = "SHEET_TM";
    }

    public class PortfolioRoot
    {
        public Portfolio portfolio { get; set; }
    }

    public class Portfolio
    {
        public List<PortfolioProduct> cable { get; set; }

        public List<PortfolioProduct> dsl { get; set; }
    }
}
