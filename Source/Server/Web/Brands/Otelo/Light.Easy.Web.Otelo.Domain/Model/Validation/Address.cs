using Newtonsoft.Json;

namespace Light.Easy.Web.Otelo.Domain.Model.Validation
{
    public class Address : Validation.Person
    {
        [JsonProperty("address")]
        public Base.Address AddressModel { get; set; }
    }
}
