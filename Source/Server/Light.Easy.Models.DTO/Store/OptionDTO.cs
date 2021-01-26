namespace Light.Easy.Domain.Data.DTO
{
    using AutoMapper;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Enums;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Linq;

    public class OptionDTO : IdName, IMapFrom<Option>, IHaveCustomMappings
    {
        [JsonProperty("name")]
        public EServiceType Type { get; set; }

        [JsonProperty("excludes")]
        public IEnumerable<string> Excludes { get; set; }

        [JsonProperty("children")]
        public IEnumerable<OptionDTO> Children { get; set; } = new List<OptionDTO>();

        [JsonProperty("mandatory")]
        public bool Mandatory { get; set; }

        [JsonProperty("available")]
        public bool Available { get; set; }

        public OptionDTO(string id, string name) : base(id, name)
        { }

        public void CreateMappings(IProfileExpression configuration)
            => configuration
                    .CreateMap<Option, OptionDTO>()
<<<<<<< HEAD:Source/Server/Light.Easy.Domain.Data.DTO/OptionDTO.cs
                    .ForMember(x => x.Excludes,
=======
                    .ForMember(x => x.Excludes, 
>>>>>>> sample-saga:Source/Server/Light.Easy.Models.DTO/Store/OptionDTO.cs
                                y => y.MapFrom(z => z.ExcludesOptions.Select(x => x.Exclude.Key)));
    }
}
