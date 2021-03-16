namespace Light.Easy.Core.Storage.Azure.Domain
{
    public interface IBlobFileSaved<T>
    {
        T Id { get; set; }
    }
}
