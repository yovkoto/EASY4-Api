namespace Light.Easy.Web.Otelo.Domain.Model.Base
{
    using Newtonsoft.Json;

    public class Address
    {
        public string houseNumber { get; set; }

        public string street { get; set; }

        [JsonProperty("house_number")]
        public string nr { get; set; }

        public string zip { get; set; }

        public string city { get; set; }

        public string supplement { get; set; }
    }
}
