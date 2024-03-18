namespace Light.Easy.Domain.Data.DTO
{
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using AutoMapper;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Services.Mapping;

    [DebuggerDisplay("OptionDTO: {Id} inosf {OsfKey}")]
    public class OptionDTO : BaseModelBooking<string>, IMapFrom<Option>, IHaveCustomMappings, IHasOsfKey
    {
        public EServiceType Type { get; set; }

        public string OsfKey { get; set; }

        public new string Context { get; set; }

        public int BrandId { get; set; }

        public string BrandKey { get; set; }

        public IEnumerable<string> Excludes { get; set; }

        public EBusinessCase BusinessCase { get; set; }

        public IEnumerable<OptionDTO> Children { get; set; } = new List<OptionDTO>();

        public bool Mandatory { get; set; }
        public int RetailChannelId { get; set; }

        public bool Available { get; set; }

        public bool Cancelable { get; set; }

        public string StatusKey { get; set; }

        /// <summary>
        /// 2022-09-21 sm added for CS
        /// </summary>
        public EPriceType PriceType { get; set; }

        public void CreateMappings(IProfileExpression configuration)
            => configuration
                    .CreateMap<Option, OptionDTO>()
                    .ForMember(
                        x => x.Excludes,
                        y => y.MapFrom(z => z.ExcludesOptions.Select(x => x.Exclude.Key)));
    }

    public class OptionsGroupedByBrand
    {
        public string BrandId { get; set; }

        public List<OptionDTO> Options { get; set; }
    }
}
