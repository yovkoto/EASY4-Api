namespace Light.Easy.Cable.Domain.Model
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;

    public class Marketability : BaseModelContext<string>, IContainsError
    {
        public string addressId { get; set; }
    }
}
