namespace Light.Easy.Domain.Common.Interfaces
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Error;
    using System;

    public interface IHasOsfKey
    {
        string OsfKey { get; set; }

        string Id { get; set; }
    }

    public interface IContainsError
    {
        EasyException Error { get; }

        object Context { get; set; }

        void AppendError(EasyException error);
    }

    public interface IContainsSession
    {
        Guid? SessionId { get; set; }
    }

    public interface IAccessVoid
    {
        string Username { get; set; }
    }

    public interface IContainsBinary
    { 
        byte[] Binary { get; }

        string ContentType { get; }

        string Name { get; }
    }

    public interface IBusObject
    {
        ERequestState? State { get; set; }
    }

    public interface IEasyCompatible
    {
        string Compatibility { get; set; }

        object GetData();
    }
}
