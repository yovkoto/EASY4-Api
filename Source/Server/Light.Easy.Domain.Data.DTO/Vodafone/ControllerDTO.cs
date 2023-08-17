namespace Light.Easy.Domain.Data.DTO.Vodafone
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;

    public class ControllerDTO : BaseModelContext<string>, IContainsError
    {
        public string Name { get; set; }

        public string UniqueId { get; set; }

        public int ParentId { get; set; }

        public int PositionId { get; set; }
    }
}
