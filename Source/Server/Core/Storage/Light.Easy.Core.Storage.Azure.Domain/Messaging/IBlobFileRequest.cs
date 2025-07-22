namespace Light.Easy.Core.Storage.Azure.Domain.Messaging
{
    public interface IBlobFileRequest : IBlobIdentifier
    {
        bool RequiresLockedStorage { get; }

        bool IsArchive { get; }
    }
}
