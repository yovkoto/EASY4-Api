namespace Light.Easy.Web.Otelo.Domain.Model.Validation
{
    using Newtonsoft.Json;

    public class Address : Validation.Person
    {
        [JsonProperty("address")]
        public Base.Address AddressModel { get; set; }
    }
}
