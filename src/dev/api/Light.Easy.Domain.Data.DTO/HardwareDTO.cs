namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Shared.Enums;
    using Light.Easy.Domain.Shared.Models;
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
