namespace Light.Easy.Srg.Domain.Classes.DTO
{
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;

    /// <summary>
    /// Use this class for logging purposes as it doesn't render the data.
    /// </summary>
    public class SRBSignalRMessageBase
    {
        public string SRBChainId { get; set; }

        public ERequestType Type { get; set; }

        [JsonIgnore]
        protected string InternalData { get; set; }

        public int DataSize => InternalData.Length;
    }
}
