namespace Light.Easy.Domain.Common.Interfaces
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Error;

    public interface IContainsError
    {
        EasyException error { get; }

        object context { get; set; }

        void AppendError(EasyException error);
    }

    public interface IAccessVoid
    {
        string username { get; set; }
    }

    public interface IContainsBinary
    { 
        byte[] binary { get; }

        string contentType { get; }

        string name { get; }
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
