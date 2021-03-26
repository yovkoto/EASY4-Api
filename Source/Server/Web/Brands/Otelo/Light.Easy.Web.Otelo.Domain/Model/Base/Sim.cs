
namespace Light.Easy.Web.Otelo.Domain.Model.Base
{
    using Newtonsoft.Json;

    public class Sim
    {
        [JsonProperty("icc_id")]
        public string id { get; set; }
    }
}
