namespace Light.Easy.Core.Storage.Azure.Domain.Messaging
{
    public interface IBlobFileUploadResponse<T>
    {
        T Id { get; set; }
    }
}
