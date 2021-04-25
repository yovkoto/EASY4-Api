namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    using Newtonsoft.Json;

    public class OrderInitiate : Order
    {
    }

    /// <summary>
    /// response data for <see cref="OrderInitiate"></see>
    /// </summary>
    public class OrderInitiated
    {
        [JsonProperty("process_id")]
        public string ProcessId { get; set; }

        [JsonProperty("created_contract_documents")]
        public CreatedContractDocumets Documents { get; set; }
    }
}
