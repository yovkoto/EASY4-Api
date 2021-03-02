namespace Light.Easy.Domain.Abstractions
{
    using System.Threading.Tasks;

    public interface ICache
    {
        Task<T> GetObject<T>(string key);

        Task<T> GetObject<T>(ICacheable item);

        Task SetObject(string key, object item, int minutesExpiration = 0);
    }

    public interface ICacheable
    {
        string Key { get; }
    }
}
