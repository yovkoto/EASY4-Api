namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class HardwareDTO : BaseModel<string>, IMapFrom<Hardware>
    {
        public string osfKey { get; set; }

        public EBusinessCase businessCase { get; set; }

        public EActivationType activationType { get; set; }

        public List<OptionDTO> options { get; set; } = new List<OptionDTO>();
    }
}
