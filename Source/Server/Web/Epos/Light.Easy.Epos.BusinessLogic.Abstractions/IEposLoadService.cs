namespace Light.Easy.Epos.BusinessLogic.Abstractions
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IEposLoadService
    {
        Task SetKeyValue(string key, int value);

        Task<KeyValuePair<string, int>> KeyValue(string key);

        Task IncrementKeyValue(string key);

        Task DecrementKeyValue(string key);

        Task<KeyValuePair<string, int>> GetEposClientWithLeastLoad();

        Task<KeyValuePair<string, int>> CheckEachEposClient(string orderId);
    }
}
