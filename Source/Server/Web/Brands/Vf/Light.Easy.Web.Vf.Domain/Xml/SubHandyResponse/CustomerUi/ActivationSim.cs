namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels;

    public class ActivationSim
    {
        public string name { get; set; }

        public Fee price { get; set; }

        public string id { get; set; }

        public int activateByCustomer { get; set; }
    }
}
