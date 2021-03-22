namespace Light.Easy.Domain.Abstractions
{
    using System.Threading.Tasks;

    public interface ICache
    {
        Task<T> GetObject<T>(string key);

        Task<T> GetObject<T>(ICacheable item);

        Task SetObject(string key, object item, int minutesExpiration = 0);

        Task SetObject(ICacheable item, int minutesExpiration = 0);

        Task<T> GetAndRemoveObject<T>(ICacheable item);
    }

    public interface ICacheable
    {
        string key { get; }
    }
}
