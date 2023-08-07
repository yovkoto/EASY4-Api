namespace Light.Easy.Domain.Common.Interfaces
{
    using Light.Easy.Domain.Common.Enums;

    public interface IDirty
    {
        EDirty Dirty { get; set; }

        bool IsNew { get; }

        object GetId();
    }
}
