namespace Light.Easy.Domain.Common.Interfaces
{
    using Light.Easy.Domain.Common.Enums;

    public interface IDirty : IHasId
    {
        EDirty Dirty { get; set; }

        bool IsNew { get; }
    }
}
