namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class HardwareDTO : BaseModel<string>, IMapFrom<Hardware>
    {
        [JsonProperty("businessCase")]
        public EBusinessCase BusinessCase { get; set; }

        [JsonProperty("activationType")]
        public EActivationType ActivationType { get; set; }

        [JsonProperty("options")]
        public List<OptionDTO> Options { get; set; } = new List<OptionDTO>();
    }
}
