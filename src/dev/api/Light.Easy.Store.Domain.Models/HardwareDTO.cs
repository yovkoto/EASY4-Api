namespace Light.Easy.Store.Domain.DTO
{
    using Light.Easy.Shared.Enums;
    using Light.Easy.Shared.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class HardwareDTO : IdName
    {
        [JsonProperty("businessCase")]
        public EBusinessCase BusinessCase { get; set; }

        [JsonProperty("activationType")]
        public EActivationType ActivationType { get; set; }

        [JsonProperty("options")]
        public List<OptionDTO> Options { get; set; } = new List<OptionDTO>();

        public HardwareDTO(string id, string name) : base(id, name)
        { }
    }
}
