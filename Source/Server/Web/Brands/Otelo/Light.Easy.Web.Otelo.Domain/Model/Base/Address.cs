namespace Light.Easy.Web.Otelo.Domain.Model.Base
{
    using Newtonsoft.Json;

    public class Address
    {
        // public string HouseNumber { get; set; }

        public string Street { get; set; }

        [JsonProperty("house_number")]
        public string Nr { get; set; }

        public string Zip { get; set; }

        public string City { get; set; }

        public string Supplement { get; set; }
    }
}
