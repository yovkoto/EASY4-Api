namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Newtonsoft.Json;

    public class CustomerContractTerminationCancellation : BaseModelContext<object>, IContainsError
    {
        public bool Cancelable { get; set; }


        [JsonProperty("termination_reasons")]
        public object[] TerminationReasons { get; set; }
    }
}
