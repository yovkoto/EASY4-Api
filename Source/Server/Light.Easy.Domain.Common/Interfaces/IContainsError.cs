namespace Light.Easy.Domain.Common.Interfaces
{
    using System;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Error;

    public interface IHasOsfKey
    {
        string OsfKey { get; set; }

        string Id { get; set; }
    }

    public interface IContainsError
    {
        EasyException Error { get; }

        object Context { get; set; }

        /// <summary>
        /// Will add the given error object to the containing object.
        /// </summary>
        /// <param name="error">Object of type <see cref="EasyException"/>.</param>
        void AppendError(EasyException error);
    }

    public class ContainsError : IContainsError
    {
        public EasyException Error { get; set; }

        public object Context { get; set; }

        public void AppendError(EasyException error) => this.Error = error;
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
