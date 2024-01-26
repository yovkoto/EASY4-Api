namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Services.Mapping;

    public class BlacklistDTO : BaseModel<int>, IMapFrom<Blacklist>
    {
        public string BrandId { get; set; }

        public int TypeId { get; set; }

        public string Key { get; set; }
    }
}
