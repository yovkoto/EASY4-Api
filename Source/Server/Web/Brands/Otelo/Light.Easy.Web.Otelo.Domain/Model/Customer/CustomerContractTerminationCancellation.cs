namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Newtonsoft.Json;

    public class CustomerContractTerminationCancellation
    {
        public bool cancelable { get; set; }


        [JsonProperty("termination_reasons")]
        public object[] terminationReasons { get; set; }
    }
}
