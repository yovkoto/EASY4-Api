namespace Light.Easy.Osf.Domain.Lead.Request.External
{
    using Newtonsoft.Json;

    public class CreateLeadExternalRequest : CreateLeadBaseRequest, ICreateLeadExternal
    {
        [JsonProperty("Product_Interest__c")]
        public string ProductInterest { get; set; }
    }
}
