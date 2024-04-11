namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using System;

    [Serializable]
    public class Consumption
    {
        public ConsumptionItem data { get; set; }
    }

    [Serializable]
    public class ConsumptionItem
    {
        public double Consumed { get; set; }

        public double Remaining { get; set; }

        public double Total { get; set; }

        public string Unit { get; set; }
    }
}
