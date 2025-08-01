namespace Light.Easy.Srg.Domain.Classes.DTO.External.Outgoing
{
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;

    public class SRBSignalRMessageBase
    {
        public string SRBChainId { get; set; }

        public ERequestType Type { get; set; }

        [JsonIgnore]
        protected string InternalData {  get; set; }

        public int DataSize => InternalData.Length;
    }
}
