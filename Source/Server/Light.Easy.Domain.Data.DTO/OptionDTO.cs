namespace Light.Easy.Domain.Data.DTO
{
    using AutoMapper;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Common.Enums;
    using System.Collections.Generic;
    using System.Linq;

    public class OptionDTO : BaseModelBooking<string>, IMapFrom<Option>, IHaveCustomMappings
    {
        public EServiceType type { get; set; }

        public string osfKey { get; set; }

        public new string context { get; set; }

        public IEnumerable<string> excludes { get; set; }

        public EBusinessCase businessCase { get; set; }

        public IEnumerable<OptionDTO> children { get; set; } = new List<OptionDTO>();

        public bool mandatory { get; set; }

        public bool available { get; set; }

        public void CreateMappings(IProfileExpression configuration)
            => configuration
                    .CreateMap<Option, OptionDTO>()
                    .ForMember(x => x.excludes,
                                y => y.MapFrom(z => z.excludesOptions.Select(x => x.exclude.key)));
    }
}
