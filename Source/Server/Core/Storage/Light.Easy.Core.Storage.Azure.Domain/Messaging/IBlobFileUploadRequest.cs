namespace Light.Easy.Core.Storage.Azure.Domain.Messaging
{
    public interface IBlobFileUploadRequest : IBlobFileData, IBlobIdentifier
    {
        bool RequiresLockedStorage { get; }
    }
}
