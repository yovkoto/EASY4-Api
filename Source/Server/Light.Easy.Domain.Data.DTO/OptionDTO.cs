namespace Light.Easy.Domain.Data.DTO
{
    using AutoMapper;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Linq;

    public class OptionDTO : BaseModel<string>, IMapFrom<Option>, IHaveCustomMappings
    {
        //[JsonProperty("name")]
        public EServiceType Type { get; set; }

        [JsonProperty("excludes")]
        public IEnumerable<string> Excludes { get; set; }

        [JsonProperty("children")]
        public IEnumerable<OptionDTO> Children { get; set; } = new List<OptionDTO>();

        [JsonProperty("mandatory")]
        public bool Mandatory { get; set; }

        [JsonProperty("available")]
        public bool Available { get; set; }

        public void CreateMappings(IProfileExpression configuration)
            => configuration
                    .CreateMap<Option, OptionDTO>()
                    .ForMember(x => x.Excludes,
                                y => y.MapFrom(z => z.ExcludesOptions.Select(x => x.Exclude.Key)));
    }
}
