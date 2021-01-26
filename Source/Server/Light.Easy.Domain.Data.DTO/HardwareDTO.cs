namespace Light.Easy.Domain.Data.DTO
{
<<<<<<< HEAD
    using Light.Easy.Domain.Shared.Enums;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class HardwareDTO : IdName
=======
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Enums;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class HardwareDTO : BaseModel<string>, IMapFrom<Hardware>
>>>>>>> sample-saga
    {
        [JsonProperty("businessCase")]
        public EBusinessCase BusinessCase { get; set; }

        [JsonProperty("activationType")]
        public EActivationType ActivationType { get; set; }

        [JsonProperty("options")]
        public List<OptionDTO> Options { get; set; } = new List<OptionDTO>();
<<<<<<< HEAD

        public HardwareDTO(string id, string name) : base(id, name)
        { }
=======
>>>>>>> sample-saga
    }
}
