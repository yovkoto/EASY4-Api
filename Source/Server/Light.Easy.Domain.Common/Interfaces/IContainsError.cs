namespace Light.Easy.Domain.Common.Interfaces
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Shared.Error;

    public interface IContainsError
    {
        EasyException error { get; }

        void AppendError(EasyException error);
    }

    public interface IBusObject
    {
        ERequestState state { get; set; }
    }

    public interface IEasyCompatible
    {
        string compatibility { get; set; }
        object GetData();
    }
}
