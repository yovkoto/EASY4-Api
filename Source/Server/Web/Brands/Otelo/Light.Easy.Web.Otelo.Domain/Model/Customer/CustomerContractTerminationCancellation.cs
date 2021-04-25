namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Newtonsoft.Json;

    public class CustomerContractTerminationCancellation
    {
        public bool Cancelable { get; set; }


        [JsonProperty("termination_reasons")]
        public object[] TerminationReasons { get; set; }
    }
}
