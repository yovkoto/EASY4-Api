namespace Light.Easy.Domain.Abstractions
{
    using System.Threading.Tasks;

    public interface ICache
    {
        T GetObject<T>(string key);

        Task<T> GetObjectAsync<T>(string key);

        Task<T> GetObjectAsync<T>(ICacheable item);

        Task SetObjectAsync(string key, object item, int minutesExpiration = 0);

        Task SetObjectAsync(ICacheable item, int minutesExpiration = 0);

        Task<T> GetAndRemoveObjectAsync<T>(ICacheable item);

        Task<T> GetAndRemoveObjectAsync<T>(string key);

        Task RemoveAsync(string key);

        Task Refresh(string key, int minutesExpiration = 0);

        Task Clear(string pattern);
    }

    public interface ICacheable
    {
        string Key { get; }
    }
}
