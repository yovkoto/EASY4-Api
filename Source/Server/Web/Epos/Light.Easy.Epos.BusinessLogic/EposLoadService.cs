namespace Light.Easy.Epos.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Model;
    using Newtonsoft.Json;

    //public class EposLoadService : ICacheHash, IEposLoadService
    //{
    //    private const int FiveMinutes = 5;

    //    private readonly ICache cache;

    //    public EposLoadService(ICache cache)
    //    {
    //        this.cache = cache;

    //        this.InitializeAsync().ConfigureAwait(false);
    //    }

    //    public string DictKey => "epos-client";

    //    private async Task InitializeAsync()
    //    {
    //        var allEposClients = await this.AllKeyValues();

    //        if (allEposClients.All(x => x.Key != Environment.MachineName))
    //        {
    //            // by default, we assume that when we start the app the epos client will be up
    //            EposClient eposClient = new EposClient
    //            {
    //                EposClientName = Environment.MachineName,
    //                QueueLength = 0,
    //                IsEposClientUp = true,
    //                RequestDateTime = default,
    //                ResponseDateTime = default,
    //            };

    //            string data = JsonConvert.SerializeObject(eposClient);

    //            await this.cache.HashSetAsync(this.DictKey, Environment.MachineName, data);
    //        }
    //    }

    //    public async Task<KeyValuePair<string, EposClient>> GetEposClient(string key)
    //    {
    //        string eposClient = await this.cache.HashGetAsync<string>(DictKey, key);
    //        EposClient eposData = JsonConvert.DeserializeObject<EposClient>(eposClient);
    //        return new KeyValuePair<string, EposClient>(key, eposData);
    //    }

    //    public async Task Update(Action<EposClient> apply)
    //    {
    //        var eposLoadData = await this.GetEposClient(key);

    //        eposLoadData.Value.EposClientName ??= key;

    //        if (numberOfFilesToIncrement != 0)
    //        {
    //            eposLoadData.Value.QueueLength += numberOfFilesToIncrement;
    //        }

    //        if (requestDateTime != default)
    //        {
    //            eposLoadData.Value.RequestDateTime = requestDateTime;
    //        }

    //        if (responseDateTime != default)
    //        {
    //            eposLoadData.Value.ResponseDateTime = responseDateTime;
    //        }

    //        string data = JsonConvert.SerializeObject(eposLoadData.Value);

    //        await this.cache.HashSetAsync(this.DictKey, key, data);
    //    }

    //    public async Task SetEposLoadData(string key,EposClient data)
    //    {
    //        string eposData = JsonConvert.SerializeObject(data);
    //        await this.cache.HashSetAsync(DictKey, key, eposData);
    //    }

    //    public async Task<KeyValuePair<string, EposClient>> GetEposClientWithLeastLoad()
    //    {
    //        IDictionary<string, EposClient> eposClientsLoad = await this.AllKeyValues();
    //        return eposClientsLoad.OrderBy(x => x.Value.QueueLength).First();
    //    }

    //    public async Task<bool> CheckIsEposClientFreezeForMoreThanFiveMinutes(string key)
    //    {
    //        await this.Update(key, default, DateTime.Now, 0);

    //        var updatedEposClient = await this.GetEposClient(key);

    //        TimeSpan timeDifference = updatedEposClient.Value.ResponseDateTime - updatedEposClient.Value.RequestDateTime;

    //        if (timeDifference.TotalMinutes > FiveMinutes)
    //        {
    //            updatedEposClient.Value.IsEposClientUp = false;
    //            await this.SetEposLoadData(key, updatedEposClient.Value);
    //            return true;
    //        }

    //        return false;
    //    }

    //    public async Task<KeyValuePair<string, EposClient>> CheckEachEposClient(string orderId)
    //    {
    //        IDictionary<string, EposClient> allClients = await this.AllKeyValues();

    //        foreach (KeyValuePair<string, EposClient> client in allClients)
    //        {
    //            string key = $"{client.Key}:requests:{orderId}";

    //            string endpointName = await this.cache.GetObjectAsync<string>(key);

    //            if (endpointName != null)
    //            {
    //                return client;
    //            }
    //        }

    //        return default;
    //    }

    //    public async Task<ICollection<KeyValuePair<string, EposClient>>> GetAllEposClientsDown(EServiceStatus status)
    //    {
    //        IDictionary<string, EposClient> allClients = await this.AllKeyValues();

    //        return allClients.Where(client => client.Value.Status.HasFlag(status)).ToList();
    //    }

    //    private async Task<IDictionary<string, EposClient>> AllKeyValues()
    //    {
    //        Dictionary<string, EposClient> data = new Dictionary<string, EposClient>();

    //        var clients = await this.cache.HashGetAllAsync<string>(this.DictKey);

    //        foreach (KeyValuePair<string, string> client in clients)
    //        {
    //            EposClient eposClient = JsonConvert.DeserializeObject<EposClient>(client.Value);

    //            data.Add(client.Key, eposClient);
    //        }

    //        return data;
    //    }
    //}
}
